const removeAllClass = (elementClass, classToRemove, element = document) => {
    element.querySelectorAll(elementClass).forEach(item => {
        item.classList.remove(classToRemove);
    });
}

// Custom selectors
const $ = (selector) => document.querySelector(selector);
const $$ = (selector) => document.querySelectorAll(selector);

// Document ready event handler
document.addEventListener('DOMContentLoaded', function() {
    // Hide loading screen
    const loadingElement = document.getElementById('loading');
    if (loadingElement) {
        loadingElement.classList.add('d-none');
    }
    
    // Initialize event handlers
    handleHeaderEvents();
    handleContactButtonEvents();
});

function slideToggle(element, duration = 300) {
  if (!element) return;

  const isHidden = window.getComputedStyle(element).display === 'none';

  if (isHidden) {
    element.style.display = 'block';
    const height = element.scrollHeight;
    element.style.height = '0';
    element.style.overflow = 'hidden';
    element.style.transition = `height ${duration}ms ease-in-out`;

    requestAnimationFrame(() => {
      element.style.height = `${height}px`;
    });

    setTimeout(() => {
      element.style.height = '';
      element.style.overflow = '';
      element.style.transition = '';
    }, duration);
  } else {
    const height = element.scrollHeight;
    element.style.height = `${height}px`;
    element.style.overflow = 'hidden';
    element.style.transition = `height ${duration}ms ease-in-out`;

    requestAnimationFrame(() => {
      element.style.height = '0';
    });

    setTimeout(() => {
      element.style.display = 'none';
      element.style.height = '';
      element.style.overflow = '';
      element.style.transition = '';
    }, duration);
  }
}

const handleHeaderEvents = () => {
  // Event listener for showing menu1
  $('#showmenu1')?.addEventListener('click', function (e) {
    e.preventDefault();
    e.stopPropagation();
    slideToggle($('.menu1'));
  });

  // Event listener for showing menu
  $('#showmenu')?.addEventListener('click', function (e) {
    e.preventDefault();
    e.stopPropagation();
    slideToggle($('.menu'));
  });
}

const handleContactButtonEvents = () => {
  const trigger = $('#button-group-primary');
  const container = $('#button-group');
  trigger?.addEventListener('click', () => {
    container?.classList.toggle('active');
  })
}