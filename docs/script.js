fetch('/api/cinema')
    .then(response => response.json())
    .then(data => {
        const cinema = data[0];

        const info = document.getElementById('cinema-info');

        if (cinema) {
            info.innerHTML = `
                <h3>${cinema.cinemaName}</h3>
                <p>آدرس: ${cinema.address}</p>
                <p>شماره تماس: ${cinema.phone}</p>
            `;
        } else {
            info.textContent = 'اطلاعات سینما پیدا نشد.';
        }
    })
    .catch(error => {
        document.getElementById('cinema-info').textContent =
            'دریافت اطلاعات با خطا مواجه شد.';
        console.error(error);
    });



let selectedDate = '2026-12-20';

let allMovies = [];
let allShowtimes = [];

const movieList = document.getElementById('movie-list');

function displayMovies() {

    movieList.innerHTML = '';

    const dailyShowtimes = allShowtimes.filter(showtime =>
        showtime.showDate.substring(0, 10) === selectedDate
    );

    const dailyMovieIds = [
        ...new Set(dailyShowtimes.map(showtime => showtime.movieID))
    ];

    const dailyMovies = allMovies.filter(movie =>
        dailyMovieIds.includes(movie.movieID)
    );

    if (dailyMovies.length === 0) {
        movieList.textContent = 'در این تاریخ فیلمی نمایش داده نمی‌شود.';
        return;
    }

    dailyMovies.forEach(movie => {

        const card = document.createElement('div');
        card.className = 'movie-card';

       const posters = {
    2: 'borsiyeh.webp',
    3: 'someriha.webp',
    4: 'zogh-marg.webp',
    5: 'chand-zan-digar.webp',
    6: 'haraj-payan-fasl.webp'
};

const poster = document.createElement('img');

poster.src = `/images/${posters[movie.movieID]}`;
poster.alt = `پوستر فیلم ${movie.title}`;
poster.className = 'movie-poster';

card.appendChild(poster);

        const title = document.createElement('h3');
        title.textContent = movie.title;

        const duration = document.createElement('p');
        duration.textContent = `مدت زمان: ${movie.duration} دقیقه`;

        const year = document.createElement('p');
        year.textContent = `سال انتشار: ${movie.releaseYear}`;

        const director = document.createElement('p');
        director.textContent = `کارگردان: ${movie.director || 'ثبت نشده'}`;

        const rating = document.createElement('p');
        rating.textContent = `رده سنی: ${movie.ageRating || 'ثبت نشده'}`;

        const genres = document.createElement('p');
        genres.textContent = `ژانر: ${movie.genres?.join('، ') || 'ثبت نشده'}`;

       card.append(title, duration, year, director, genres, rating);

card.style.cursor = 'pointer';

card.addEventListener('click', () => {
    displaySelectedMovie(movie);
});

movieList.appendChild(card);
    });
}

Promise.all([
    fetch('/api/movies-with-genres').then(response => response.json()),
    fetch('/api/showtimes').then(response => response.json())
])
.then(([movies, showtimes]) => {

    allMovies = movies;
    allShowtimes = showtimes;

    if (allShowtimes.length > 0) {

        const dates = allShowtimes
            .map(showtime => showtime.showDate.substring(0, 10))
            .sort();

        selectedDate = dates[0];

        document.querySelectorAll('.date-btn').forEach(button => {
            button.classList.toggle(
                'active',
                button.dataset.date === selectedDate
            );
        });

        document.getElementById('movies-title').style.display = 'block';
        document.getElementById('movie-list').style.display = '';

        displayMovies();
    }

})
.catch(error => {
    console.error(error);
    movieList.textContent = 'دریافت اطلاعات فیلم‌ها با خطا مواجه شد.';
});

document.querySelectorAll('.date-btn').forEach(button => {

    button.addEventListener('click', () => {

        document.querySelectorAll('.date-btn').forEach(btn => {
            btn.classList.remove('active');
        });

        button.classList.add('active');

        selectedDate = button.dataset.date;

        // بستن بخش‌های مربوط به تاریخ قبلی
document.getElementById('selected-movie-showtimes').innerHTML = '';
document.getElementById('seat-selection').innerHTML = '';
document.getElementById('customer-form').style.display = 'none';
document.getElementById('booking-result').style.display = 'none';

        document.getElementById('movies-title').style.display = 'block';
        document.getElementById('movie-list').style.display = '';

        displayMovies();

         document.getElementById('movie-list').scrollIntoView({
            behavior: 'smooth',
            block: 'start'
        });
    });

});



Promise.all([
    fetch('/api/halls').then(response => response.json()),
    fetch('/api/seats').then(response => response.json())
])
.then(([halls, seats]) => {
    const hallList = document.getElementById('hall-list');
    const seatLayout = document.getElementById('seat-layout');
    const selectedHall = document.getElementById('selected-hall');

    hallList.innerHTML = '';

    halls.forEach(hall => {
        const hallSeats = seats
            .filter(seat => seat.hallID === hall.hallID)
            .sort((a, b) =>
                a.rowNumber - b.rowNumber ||
                a.seatNumber - b.seatNumber
            );

        const card = document.createElement('div');
        card.className = 'movie-card';
        card.style.cursor = 'pointer';

        const title = document.createElement('h3');
        title.textContent = hall.hallName;

        const capacity = document.createElement('p');
        capacity.textContent =
            `ظرفیت سالن: ${hallSeats.length} صندلی`;

        card.append(title, capacity);

        card.addEventListener('click', () => {

            console.log("کارت سالن کلیک شد:", hall.hallName);
            
            selectedHall.textContent =
                `صندلی‌های ${hall.hallName}`;

            seatLayout.innerHTML = '';

            const rows = {};

            hallSeats.forEach(seat => {
                if (!rows[seat.rowNumber]) {
                    rows[seat.rowNumber] = [];
                }

                rows[seat.rowNumber].push(seat);
            });

            Object.keys(rows)
                .sort((a, b) => Number(a) - Number(b))
                .forEach(rowNumber => {
                    const row = document.createElement('div');
                    row.className = 'seat-row';

                    rows[rowNumber].forEach(seat => {
                        const seatBox = document.createElement('div');
                        seatBox.className = 'seat';
                        seatBox.textContent = seat.seatNumber;
                        seatBox.title =
                            `ردیف ${rowNumber} - صندلی ${seat.seatNumber}`;

                        row.appendChild(seatBox);
                    });

                    seatLayout.appendChild(row);
                });

            if (hallSeats.length === 0) {
                seatLayout.textContent =
                    'برای این سالن صندلی ثبت نشده است.';
            }
        });

        hallList.appendChild(card);
    });
})
.catch(error => {
    console.error(error);
    document.getElementById('hall-list').textContent =
        'دریافت اطلاعات سالن‌ها با خطا مواجه شد.';
});


function displaySelectedMovie(movie) {

    const showtimeList = document.getElementById('selected-movie-showtimes');

    showtimeList.innerHTML = '';

    const seatContainer = document.getElementById('seat-selection');
    seatContainer.innerHTML = '';

    const movieShowtimes = allShowtimes.filter(showtime =>
        showtime.movieID === movie.movieID &&
        showtime.showDate.substring(0, 10) === selectedDate
    );

    const heading = document.createElement('h2');
    heading.textContent = `سانس‌های فیلم ${movie.title}`;

    showtimeList.appendChild(heading);

    movieShowtimes.forEach(showtime => {

        const card = document.createElement('div');
        card.className = 'movie-card';

        const hall = document.createElement('p');
        hall.textContent = `سالن شماره ${showtime.hallID}`;

        const time = document.createElement('p');
        time.textContent =
            `${showtime.startTime.substring(0, 5)} تا ${showtime.endTime.substring(0, 5)}`;

        const price = document.createElement('p');
        price.textContent =
            `قیمت بلیت: ${showtime.ticketPrice.toLocaleString('fa-IR')} تومان`;

        const button = document.createElement('button');
        button.type = 'button';
        button.textContent = 'انتخاب صندلی';
        button.className = 'date-btn';

       button.addEventListener('click', () => {
       displaySeats(showtime.showtimeID);

    setTimeout(() => {
        document.getElementById('seat-selection').scrollIntoView({
            behavior: 'smooth',
            block: 'start'
        });
    }, 300);
});

        card.append(hall, time, price, button);
        showtimeList.appendChild(card);
    });

    showtimeList.scrollIntoView({ behavior: 'smooth' });
}

async function displaySeats(showtimeId) {

    const seatContainer = document.getElementById('seat-selection');

    seatContainer.innerHTML = '<p>در حال دریافت صندلی‌ها...</p>';

    const response = await fetch(`/api/showtime-seats/${showtimeId}`);
    const seats = await response.json();

    seatContainer.innerHTML = '';

    const heading = document.createElement('h2');
    heading.textContent = 'انتخاب صندلی';

    seatContainer.appendChild(heading);

    const selectedInfo = document.createElement('p');
    selectedInfo.textContent = 'هنوز صندلی انتخاب نشده است';

    seatContainer.appendChild(selectedInfo);

    let selectedSeat = null;
    const rows = {};

    seats.forEach(seat => {
        if (!rows[seat.rowNumber]) {
            rows[seat.rowNumber] = [];
        }

        rows[seat.rowNumber].push(seat);
    });

    Object.keys(rows).forEach(rowNumber => {

        const row = document.createElement('div');
        row.className = 'seat-row';

        rows[rowNumber].forEach(seat => {

            const button = document.createElement('button');
            button.type = 'button';

            button.textContent = seat.seatNumber;
            button.className = seat.isReserved
                ? 'seat reserved'
                : 'seat available';

           button.disabled = seat.isReserved;
           console.log('Seat status:', seat.seatID, seat.isReserved);

       if (!seat.isReserved) {
           button.addEventListener('click', () => {

            console.log('Seat clicked:', seat.seatID);

        document.querySelectorAll('#seat-selection .seat.selected')
            .forEach(selectedSeat => {
                selectedSeat.classList.remove('selected');
            });

        button.classList.add('selected');

        selectedSeat = seat;

        selectedInfo.textContent =
        `صندلی ردیف ${seat.rowNumber}، شماره ${seat.seatNumber} انتخاب شد`;
    });
}

        row.appendChild(button);

        });

        seatContainer.appendChild(row);
    });

    const confirmButton = document.createElement('button');

confirmButton.textContent = 'تأیید انتخاب صندلی';
confirmButton.className = 'date-btn seat-confirm-button';

confirmButton.addEventListener('click', () => {

    if (!selectedSeat) {
        selectedInfo.textContent = 'لطفاً ابتدا یک صندلی انتخاب کنید.';
        return;
    }

    selectedInfo.textContent =
        `انتخاب شما تأیید شد: ردیف ${selectedSeat.rowNumber}، صندلی ${selectedSeat.seatNumber}`;

    const customerForm = document.getElementById('customer-form');

    customerForm.style.display = 'block';

    customerForm.dataset.showtimeId = showtimeId;
    customerForm.dataset.seatId = selectedSeat.seatID;

    customerForm.scrollIntoView({
        behavior: 'smooth',
        block: 'center'
    });

});


seatContainer.appendChild(confirmButton);
}


document.getElementById('booking-submit').addEventListener('click', async () => {

    const customerForm = document.getElementById('customer-form');

    const requestData = {
        fullName: document.getElementById('customer-name').value.trim(),
        phone: document.getElementById('customer-phone').value.trim(),
        email: document.getElementById('customer-email').value.trim() || null,
        paymentMethod: document.getElementById('payment-method').value,
        showtimeID: Number(customerForm.dataset.showtimeId),
        seatID: Number(customerForm.dataset.seatId)
    };

    if (!requestData.fullName || !requestData.phone) {
    alert('لطفاً نام و شماره موبایل را وارد کنید.');
    return;
}

const phonePattern = /^09[0-9]{9}$/;

if (!phonePattern.test(requestData.phone)) {
    alert('شماره موبایل باید ۱۱ رقم باشد و با 09 شروع شود.');
    return;
}

    try {
        const response = await fetch('/api/bookings', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(requestData)
        });

        const result = await response.json();

        if (!response.ok) {
            alert(result.message || result);
            return;
        }

        const detailsResponse = await fetch(
    `/api/bookings/${result.bookingID}`
);

if (!detailsResponse.ok) {
    alert('رزرو ثبت شد، اما دریافت جزئیات آن با مشکل مواجه شد.');
    return;
}

const booking = await detailsResponse.json();

document.getElementById('result-booking-id').textContent =
    booking.bookingID;

document.getElementById('result-customer-name').textContent =
    booking.customerName;

document.getElementById('result-movie-name').textContent =
    booking.movieName;

document.getElementById('result-show-date').textContent =
    new Date(booking.showDate).toLocaleDateString('fa-IR-u-ca-persian');

document.getElementById('result-show-time').textContent =
    String(booking.startTime).substring(0, 5);

document.getElementById('result-hall').textContent =
    `سالن ${booking.hallID}`;

document.getElementById('result-seat').textContent =
    `ردیف ${booking.rowNumber}، صندلی ${booking.seatNumber}`;

document.getElementById('result-price').textContent =
    Number(booking.priceToman).toLocaleString('fa-IR');

document.getElementById('result-booking-status').textContent =
    booking.bookingStatus === 'Pending' ? 'در انتظار تأیید' : booking.bookingStatus;

document.getElementById('result-payment-status').textContent =
    booking.paymentStatus === 'Pending' ? 'در انتظار پرداخت' : booking.paymentStatus;

document.getElementById('booking-result').style.display = 'block';

document.getElementById('customer-form').style.display = 'none';

document.getElementById('booking-result').scrollIntoView({
    behavior: 'smooth',
    block: 'center'
});

    } catch (error) {
        console.error(error);
        alert('ارتباط با سرور برقرار نشد.');
    }
});

document.getElementById('back-to-movies').addEventListener('click', () => {

    // مخفی کردن نتیجه رزرو
    document.getElementById('booking-result').style.display = 'none';

    // مخفی کردن فرم مشتری
    document.getElementById('customer-form').style.display = 'none';

    // پاک کردن بخش صندلی‌ها
    document.getElementById('seat-selection').innerHTML = '';

    // پاک کردن اطلاعات فرم
    document.getElementById('customer-name').value = '';
    document.getElementById('customer-phone').value = '';
    document.getElementById('customer-email').value = '';

    // بازگشت به انتخاب تاریخ
    document.getElementById('date-list').scrollIntoView({
        behavior: 'smooth',
        block: 'start'
    });

});
// مخفی بودن نتیجه رزرو هنگام ورود به سایت
document.getElementById('booking-result').style.display = 'none';





