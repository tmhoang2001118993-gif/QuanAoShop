(function () {
    // Menu thu gọn trên điện thoại
    var burger = document.querySelector('.burger');
    var menu = document.getElementById('mainmenu');
    if (burger && menu) {
        burger.addEventListener('click', function () {
            var open = menu.classList.toggle('open');
            burger.setAttribute('aria-expanded', open ? 'true' : 'false');
        });
    }

    // Banner ảnh động ở trang chủ
    var banner = document.querySelector('.banner');
    if (!banner) return;

    var track = banner.querySelector('.slides');
    var n = banner.querySelectorAll('.slide').length;
    var dots = banner.querySelectorAll('.bn-dots button');
    var i = 0, timer = null;

    function go(k) {
        i = (k + n) % n;
        track.style.transform = 'translateX(-' + (i * 100) + '%)';
        dots.forEach(function (d, x) {
            d.classList.toggle('on', x === i);
            d.setAttribute('aria-current', x === i ? 'true' : 'false');
        });
    }
    function stop() { clearInterval(timer); }
    function start() {
        stop();
        if (n < 2) return;
        timer = setInterval(function () { go(i + 1); }, 5000);
    }

    banner.querySelector('.bn-prev').addEventListener('click', function () { go(i - 1); start(); });
    banner.querySelector('.bn-next').addEventListener('click', function () { go(i + 1); start(); });
    dots.forEach(function (d, x) { d.addEventListener('click', function () { go(x); start(); }); });

    banner.addEventListener('mouseenter', stop);
    banner.addEventListener('mouseleave', start);

    go(0);
    start();
})();