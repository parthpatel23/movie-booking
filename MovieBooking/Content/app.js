(function () {
  'use strict';

  var money = new Intl.NumberFormat('en-IN', { maximumFractionDigits: 0 });
  function rupees(n) { return '\u20B9' + money.format(n); }

  // ----- Movies page: filter cards by genre -----
  var filter = document.getElementById('genreFilter');
  if (filter) {
    var cards = Array.prototype.slice.call(document.querySelectorAll('.movie-card'));
    var none = document.getElementById('filterEmpty');
    filter.addEventListener('click', function (e) {
      var chip = e.target.closest('.chip');
      if (!chip) return;
      var genre = chip.getAttribute('data-genre');
      Array.prototype.forEach.call(filter.querySelectorAll('.chip'), function (c) {
        c.classList.toggle('is-active', c === chip);
        c.setAttribute('aria-pressed', c === chip ? 'true' : 'false');
      });
      var shown = 0;
      cards.forEach(function (card) {
        var match = !genre || card.getAttribute('data-genre') === genre;
        card.hidden = !match;
        if (match) shown++;
      });
      if (none) none.hidden = shown > 0;
    });
  }

  // ----- Booking page: live summary, and no more seats than the show has left -----
  var summary = document.getElementById('summary');
  if (summary) {
    var price = parseFloat(summary.getAttribute('data-price')) || 0;
    var sumShow = document.getElementById('sumShow');
    var sumSeats = document.getElementById('sumSeats');
    var total = document.getElementById('totalValue');
    var hint = document.getElementById('seatHint');
    var seatInputs = Array.prototype.slice.call(document.querySelectorAll('input[name="seats"]'));

    function checked(name) { return document.querySelector('input[name="' + name + '"]:checked'); }

    function update() {
      var show = checked('show');
      var left = show ? parseInt(show.getAttribute('data-left'), 10) : 10;

      seatInputs.forEach(function (input) {
        var tooMany = parseInt(input.value, 10) > left;
        input.disabled = tooMany;
        input.parentNode.classList.toggle('is-disabled', tooMany);
      });

      var seat = checked('seats');
      if (!seat || seat.disabled) {
        var allowed = seatInputs.filter(function (i) { return !i.disabled; });
        seat = allowed[allowed.length - 1] || null;
        if (seat) seat.checked = true;
      }
      var n = seat ? parseInt(seat.value, 10) : 0;

      if (sumShow) sumShow.textContent = show ? show.getAttribute('data-label') : 'Pick a show';
      if (sumSeats) sumSeats.textContent = n + ' \u00D7 ' + rupees(price);
      if (total) total.textContent = rupees(price * n);
      if (hint) hint.textContent = left < 10
        ? 'Only ' + left + ' seat' + (left === 1 ? '' : 's') + ' left for this show.'
        : 'Up to 10 seats per booking.';
    }

    document.addEventListener('change', function (e) {
      if (e.target.name === 'show' || e.target.name === 'seats') update();
    });

    // Day tabs: show one day's times at a time (all days stay visible without JavaScript).
    var tabs = document.getElementById('dayTabs');
    if (tabs) {
      var days = Array.prototype.slice.call(document.querySelectorAll('.day[data-day]'));
      var tabButtons = Array.prototype.slice.call(tabs.querySelectorAll('.day-tab'));

      function showDay(index, pickFirst) {
        tabButtons.forEach(function (b) {
          var on = b.getAttribute('data-day') === index;
          b.classList.toggle('is-active', on);
          b.setAttribute('aria-selected', on ? 'true' : 'false');
        });
        days.forEach(function (d) { d.hidden = d.getAttribute('data-day') !== index; });
        if (pickFirst) {
          var day = days.filter(function (d) { return d.getAttribute('data-day') === index; })[0];
          var first = day && day.querySelector('input[name="show"]');
          if (first && !day.querySelector('input[name="show"]:checked')) { first.checked = true; update(); }
        }
      }

      tabs.hidden = false;
      tabs.parentNode.classList.add('tabs-on');
      tabs.addEventListener('click', function (e) {
        var b = e.target.closest('.day-tab');
        if (b) showDay(b.getAttribute('data-day'), true);
      });
      var current = checked('show');
      var startDay = current ? current.closest('.day').getAttribute('data-day') : '0';
      showDay(startDay, false);
    }

    update();
  }
})();
