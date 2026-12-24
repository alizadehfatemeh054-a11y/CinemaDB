
using Microsoft.EntityFrameworkCore;
using CinemaDB.Server.Data;
using CinemaDB.Server.Models;
using CinemaDB.Server.Services;

var builder = WebApplication.CreateBuilder(args);

// خواندن اطلاعات اتصال از تنظیمات محرمانه
var connectionString =
    builder.Configuration.GetConnectionString("CinemaDb")
    ?? throw new InvalidOperationException("Connection string not found.");

// معرفی SQL Server به برنامه
builder.Services.AddDbContext<CinemaDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddHostedService<ExpiredReservationService>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// آزمایش اتصال به پایگاه داده
app.MapGet("/api/db-test", async (CinemaDbContext db) =>
{
    try
    {
        bool connected = await db.Database.CanConnectAsync();

        if (connected)
        {
            return Results.Ok(new
            {
                success = true,
                message = "اتصال به CinemaDB موفق بود."
            });
        }

        return Results.Problem("ارتباط با پایگاه داده برقرار نشد.");
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Database connection failed.");

        return Results.Problem(
            "اتصال به پایگاه داده ناموفق بود. تنظیمات اتصال را بررسی کنید.");
    }
});

app.MapGet("/api/cinema", async (CinemaDbContext db) =>
{
    return await db.Cinemas.ToListAsync();
});

// دریافت اطلاعات فیلم‌ها از پایگاه داده
app.MapGet("/api/movies", async (CinemaDbContext db) =>
{
    return await db.Movies.ToListAsync();
});

app.MapGet("/api/movies-with-genres", async (CinemaDbContext db) =>
{
    return await db.Movies.Select(movie => new
    {
        movie.MovieID,
        movie.Title,
        movie.Duration,
        movie.ReleaseYear,
        movie.Director,
        movie.Description,
        movie.AgeRating,

        Genres = db.MovieGenres
            .Where(mg => mg.MovieID == movie.MovieID)
            .Join(
                db.Genres,
                mg => mg.GenreID,
                genre => genre.GenreID,
                (mg, genre) => genre.GenreName
            )
            .ToList()
    }).ToListAsync();
});


app.MapGet("/api/halls", async (CinemaDbContext db) =>
{
    return await db.Halls
        .OrderBy(h => h.HallID)
        .ToListAsync();
});


app.MapGet("/api/seats", async (CinemaDbContext db) =>
{
    return await db.Seats
        .OrderBy(s => s.HallID)
        .ThenBy(s => s.RowNumber)
        .ThenBy(s => s.SeatNumber)
        .ToListAsync();
});


app.MapGet("/api/showtime-seats/{showtimeId}", async (int showtimeId, CinemaDbContext db) =>
{
    var showtime = await db.Showtimes
        .FirstOrDefaultAsync(s => s.ShowtimeID == showtimeId);

    if (showtime == null)
        return Results.NotFound("سانس پیدا نشد.");

    var now = DateTime.Now;

    // آزاد کردن رزروهایی که مهلتشان تمام شده است
    await db.Tickets
        .Where(t =>
            t.ShowtimeID == showtimeId &&
            t.TicketStatus == "Reserved" &&
            t.ReservedUntil <= now)
        .ExecuteUpdateAsync(update =>
            update.SetProperty(t => t.TicketStatus, "Expired"));

    var seats = await db.Seats
        .Where(s => s.HallID == showtime.HallID)
        .OrderBy(s => s.RowNumber)
        .ThenBy(s => s.SeatNumber)
        .Select(s => new
        {
            s.SeatID,
            s.HallID,
            s.RowNumber,
            s.SeatNumber,

            IsReserved = db.Tickets.Any(t =>
                t.ShowtimeID == showtimeId &&
                t.SeatID == s.SeatID &&
                (t.TicketStatus == "Paid" ||
                 (t.TicketStatus == "Reserved" &&
                  t.ReservedUntil > now)))
        })
        .ToListAsync();

    return Results.Ok(seats);
});

app.MapGet("/api/showtimes", async (CinemaDbContext db) =>
{
    var today = DateTime.Today;

    return await db.Showtimes
        .Where(s => s.ShowDate >= today)
        .OrderBy(s => s.ShowDate)
        .ThenBy(s => s.StartTime)
        .ToListAsync();
});


app.MapPost("/api/bookings", async (CreateBookingRequest request, CinemaDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(request.FullName) ||
        string.IsNullOrWhiteSpace(request.Phone))
    {
        return Results.BadRequest("نام و شماره تماس الزامی است.");
    }

    if (request.PaymentMethod != "Cash" &&
        request.PaymentMethod != "Card" &&
        request.PaymentMethod != "Online")
    {
        return Results.BadRequest("روش پرداخت معتبر نیست.");
    }

    var showtime = await db.Showtimes
        .FirstOrDefaultAsync(s => s.ShowtimeID == request.ShowtimeID);

    if (showtime == null)
        return Results.NotFound("سانس پیدا نشد.");

    var showtimeDateTime = showtime.ShowDate.Date.Add(showtime.StartTime);

    if (showtimeDateTime <= DateTime.Now)
        return Results.BadRequest("زمان این سانس گذشته است.");

    var seatExists = await db.Seats.AnyAsync(s =>
        s.SeatID == request.SeatID &&
        s.HallID == showtime.HallID);

    if (!seatExists)
        return Results.BadRequest("صندلی انتخاب‌شده معتبر نیست.");

    var now = DateTime.Now;

    // آزاد کردن رزروهای منقضی‌شده
    await db.Tickets
        .Where(t =>
            t.ShowtimeID == request.ShowtimeID &&
            t.TicketStatus == "Reserved" &&
            t.ReservedUntil <= now)
        .ExecuteUpdateAsync(update =>
            update.SetProperty(t => t.TicketStatus, "Expired"));

    var seatReserved = await db.Tickets.AnyAsync(t =>
        t.ShowtimeID == request.ShowtimeID &&
        t.SeatID == request.SeatID &&
        (t.TicketStatus == "Paid" ||
         (t.TicketStatus == "Reserved" && t.ReservedUntil > now)));

    if (seatReserved)
        return Results.BadRequest("این صندلی قبلاً رزرو شده است.");

    await using var transaction =
        await db.Database.BeginTransactionAsync();

    try
    {
        var customer = await db.Customers
            .FirstOrDefaultAsync(c => c.Phone == request.Phone);

        if (customer == null)
        {
            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                var emailExists = await db.Customers.AnyAsync(c =>
                    c.Email == request.Email);

                if (emailExists)
                    return Results.BadRequest("این ایمیل قبلاً ثبت شده است.");
            }

            customer = new Customer
            {
                FullName = request.FullName.Trim(),
                Phone = request.Phone.Trim(),
                Email = string.IsNullOrWhiteSpace(request.Email)
                    ? null
                    : request.Email.Trim()
            };

            db.Customers.Add(customer);
            await db.SaveChangesAsync();
        }

        var booking = new Booking
        {
            CustomerID = customer.CustomerID,
            BookingDate = now,
            BookingStatus = "Pending"
        };

        db.Bookings.Add(booking);
        await db.SaveChangesAsync();

        var ticket = new Ticket
        {
            BookingID = booking.BookingID,
            ShowtimeID = showtime.ShowtimeID,
            HallID = showtime.HallID,
            SeatID = request.SeatID,
            PriceToman = showtime.TicketPrice,
            TicketStatus = "Reserved",
            ReservedUntil = now.AddMinutes(30)
        };

        db.Tickets.Add(ticket);

        var payment = new Payment
        {
            BookingID = booking.BookingID,
            AmountToman = showtime.TicketPrice,
            PaymentMethod = request.PaymentMethod,
            PaymentStatus = "Pending",
            PaymentDate = null
        };

        db.Payments.Add(payment);

        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        return Results.Ok(new
        {
            message = "رزرو با موفقیت ثبت شد.",
            bookingID = booking.BookingID,
            ticketID = ticket.TicketID,
            amountToman = ticket.PriceToman,
            reservedUntil = ticket.ReservedUntil
        });
    }
    catch (DbUpdateException)
    {
        await transaction.RollbackAsync();
        return Results.Conflict("ثبت رزرو انجام نشد؛ احتمالاً صندلی توسط شخص دیگری انتخاب شده است.");
    }
});


app.MapGet("/api/bookings/{bookingId}", async (int bookingId, CinemaDbContext db) =>
{
    var result = await (
        from b in db.Bookings
        join c in db.Customers on b.CustomerID equals c.CustomerID
        join t in db.Tickets on b.BookingID equals t.BookingID
        join s in db.Showtimes on t.ShowtimeID equals s.ShowtimeID
        join m in db.Movies on s.MovieID equals m.MovieID
        join seat in db.Seats on t.SeatID equals seat.SeatID
        join p in db.Payments on b.BookingID equals p.BookingID
        where b.BookingID == bookingId
        select new
        {
            bookingID = b.BookingID,
            customerName = c.FullName,
            movieName = m.Title,
            showDate = s.ShowDate,
            startTime = s.StartTime,
            hallID = t.HallID,
            rowNumber = seat.RowNumber,
            seatNumber = seat.SeatNumber,
            priceToman = t.PriceToman,
            bookingStatus = b.BookingStatus,
            paymentStatus = p.PaymentStatus
        }
    ).FirstOrDefaultAsync();

    if (result == null)
        return Results.NotFound("رزرو پیدا نشد.");

    return Results.Ok(result);
});

app.Run();




