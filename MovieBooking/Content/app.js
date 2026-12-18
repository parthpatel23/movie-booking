// Live total on the booking page: price per seat x selected seats.
(function () {
  var total = document.getElementById('total');
  var out = document.getElementById('totalValue');
  if (!total || !out) return;

  var seats = document.querySelector('select[id$="ddlSeats"]');
  var price = parseFloat(total.getAttribute('data-price')) || 0;
  var money = new Intl.NumberFormat('en-IN', { style: 'currency', currency: 'INR', maximumFractionDigits: 0 });

  function update() {
    var n = seats ? parseInt(seats.value, 10) || 1 : 1;
    out.textContent = money.format(price * n);
  }

  if (seats) seats.addEventListener('change', update);
  update();
})();
