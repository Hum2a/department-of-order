(function () {
  const items = Array.from(document.querySelectorAll('.gallery-item'));
  const dialog = document.getElementById('lightbox');
  const img = document.getElementById('lightbox-img');
  const caption = document.getElementById('lightbox-caption');
  const count = document.getElementById('lightbox-count');
  const prevBtn = document.getElementById('lb-prev');
  const nextBtn = document.getElementById('lb-next');

  if (!dialog || !items.length) return;

  let index = 0;
  let lastTrigger = null;

  function show(i) {
    index = (i + items.length) % items.length;
    const item = items[index];
    const thumb = item.querySelector('img');
    // Never leave the previous picture under this caption while the new one loads.
    img.style.visibility = 'hidden';
    img.onload = img.onerror = function () { img.style.visibility = ''; };
    img.src = item.dataset.full || thumb.src;
    img.alt = thumb.alt;
    caption.textContent = item.dataset.caption || thumb.alt;
    count.textContent = (index + 1) + ' / ' + items.length;
  }

  items.forEach(function (item, i) {
    item.addEventListener('click', function () {
      lastTrigger = item;
      show(i);
      if (typeof dialog.showModal === 'function') {
        dialog.showModal();
      } else {
        dialog.setAttribute('open', '');
      }
    });
  });

  dialog.addEventListener('close', function () {
    if (lastTrigger && typeof lastTrigger.focus === 'function') {
      lastTrigger.focus();
    }
  });

  prevBtn.addEventListener('click', function () { show(index - 1); });
  nextBtn.addEventListener('click', function () { show(index + 1); });

  dialog.addEventListener('keydown', function (ev) {
    if (ev.key === 'ArrowLeft') {
      ev.preventDefault();
      show(index - 1);
    } else if (ev.key === 'ArrowRight') {
      ev.preventDefault();
      show(index + 1);
    }
  });
})();
