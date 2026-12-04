/* ============================================
   Bajaj Finance Limited — Corporate Portfolio
   Interactive JavaScript
   ============================================ */

(function () {
  'use strict';

  /* ===== Navbar Scroll Effect ===== */
  const navbar = document.getElementById('mainNav');

  function updateNavbar() {
    if (window.scrollY > 50) {
      navbar.classList.add('scrolled');
    } else {
      navbar.classList.remove('scrolled');
    }
  }

  window.addEventListener('scroll', updateNavbar, { passive: true });
  updateNavbar();

  /* ===== Close Mobile Nav on Link Click ===== */
  const navLinks = document.querySelectorAll('#navMenu .nav-link');
  const navCollapse = document.getElementById('navMenu');

  navLinks.forEach(function (link) {
    link.addEventListener('click', function () {
      if (navCollapse.classList.contains('show')) {
        var bsCollapse = bootstrap.Collapse.getInstance(navCollapse);
        if (bsCollapse) {
          bsCollapse.hide();
        } else {
          navCollapse.classList.remove('show');
        }
      }
    });
  });

  /* ===== Scroll-Triggered Animations (IntersectionObserver) ===== */
  const animatedElements = document.querySelectorAll('[data-animate]');

  if ('IntersectionObserver' in window) {
    const observer = new IntersectionObserver(
      function (entries) {
        entries.forEach(function (entry) {
          if (entry.isIntersecting) {
            const delay = entry.target.getAttribute('data-animate-delay') || 0;
            setTimeout(function () {
              entry.target.classList.add('is-visible');
            }, parseInt(delay, 10));
            observer.unobserve(entry.target);
          }
        });
      },
      {
        threshold: 0.12,
        rootMargin: '0px 0px -60px 0px',
      }
    );

    animatedElements.forEach(function (el) {
      observer.observe(el);
    });
  } else {
    animatedElements.forEach(function (el) {
      el.classList.add('is-visible');
    });
  }

  /* ===== Animated Counters ===== */
  const counters = document.querySelectorAll('[data-counter]');

  function formatNumber(value, format, suffix) {
    suffix = suffix || '';
    if (format === 'cr') {
      // Display large numbers in Indian-style crore format
      if (value >= 10000000) {
        return (value / 10000000).toFixed(0) + ' Cr+';
      } else if (value >= 100000) {
        return (value / 100000).toFixed(0) + ' L+';
      }
      return value.toLocaleString('en-IN') + suffix;
    }
    return value.toLocaleString('en-IN') + suffix;
  }

  function animateCounter(element) {
    const target = parseInt(element.getAttribute('data-counter'), 10);
    const format = element.getAttribute('data-format') || '';
    const suffix = element.getAttribute('data-suffix') || '';
    const duration = 2000;
    const startTime = performance.now();

    function update(currentTime) {
      const elapsed = currentTime - startTime;
      const progress = Math.min(elapsed / duration, 1);
      const easedProgress = 1 - Math.pow(1 - progress, 3);
      const current = Math.floor(easedProgress * target);

      element.textContent = formatNumber(current, format, suffix);

      if (progress < 1) {
        requestAnimationFrame(update);
      } else {
        element.textContent = formatNumber(target, format, suffix);
      }
    }

    requestAnimationFrame(update);
  }

  if ('IntersectionObserver' in window) {
    const counterObserver = new IntersectionObserver(
      function (entries) {
        entries.forEach(function (entry) {
          if (entry.isIntersecting) {
            animateCounter(entry.target);
            counterObserver.unobserve(entry.target);
          }
        });
      },
      { threshold: 0.5 }
    );

    counters.forEach(function (counter) {
      counterObserver.observe(counter);
    });
  } else {
    counters.forEach(function (counter) {
      const target = parseInt(counter.getAttribute('data-counter'), 10);
      const format = counter.getAttribute('data-format') || '';
      const suffix = counter.getAttribute('data-suffix') || '';
      counter.textContent = formatNumber(target, format, suffix);
    });
  }

  /* ===== Back to Top Button ===== */
  const backToTopBtn = document.getElementById('backToTop');

  function toggleBackToTop() {
    if (window.scrollY > 400) {
      backToTopBtn.classList.add('visible');
    } else {
      backToTopBtn.classList.remove('visible');
    }
  }

  window.addEventListener('scroll', toggleBackToTop, { passive: true });

  backToTopBtn.addEventListener('click', function () {
    window.scrollTo({ top: 0, behavior: 'smooth' });
  });

  /* ===== Contact Form Validation & Submit ===== */
  const contactForm = document.getElementById('contactForm');
  const formSuccess = document.getElementById('formSuccess');
  const resetFormBtn = document.getElementById('resetFormBtn');

  if (contactForm) {
    contactForm.addEventListener('submit', function (e) {
      e.preventDefault();
      e.stopPropagation();

      let isValid = true;

      // Validate required fields
      const requiredFields = contactForm.querySelectorAll('[required]');
      requiredFields.forEach(function (field) {
        if (!field.value.trim()) {
          field.classList.add('is-invalid');
          isValid = false;
        } else if (field.type === 'email') {
          const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
          if (!emailPattern.test(field.value.trim())) {
            field.classList.add('is-invalid');
            isValid = false;
          } else {
            field.classList.remove('is-invalid');
          }
        } else {
          field.classList.remove('is-invalid');
        }
      });

      if (isValid) {
        contactForm.classList.add('d-none');
        formSuccess.hidden = false;
        formSuccess.scrollIntoView({ behavior: 'smooth', block: 'center' });
      }
    });

    // Real-time validation feedback
    contactForm.querySelectorAll('.form-control').forEach(function (field) {
      field.addEventListener('input', function () {
        if (field.classList.contains('is-invalid') && field.value.trim()) {
          field.classList.remove('is-invalid');
        }
      });
    });
  }

  if (resetFormBtn) {
    resetFormBtn.addEventListener('click', function () {
      contactForm.reset();
      contactForm.classList.remove('was-validated', 'd-none');
      formSuccess.hidden = true;
      contactForm.querySelectorAll('.is-invalid').forEach(function (el) {
        el.classList.remove('is-invalid');
      });
    });
  }

  /* ===== Active Nav Link on Scroll (Scroll Spy Enhancement) ===== */
  const sections = document.querySelectorAll('section[id], header[id]');
  const allNavLinks = document.querySelectorAll('#mainNav .nav-link');

  function highlightNavLink() {
    let currentSection = '';
    const scrollPos = window.scrollY + 100;

    sections.forEach(function (section) {
      const sectionTop = section.offsetTop;
      const sectionHeight = section.offsetHeight;

      if (scrollPos >= sectionTop && scrollPos < sectionTop + sectionHeight) {
        currentSection = section.getAttribute('id');
      }
    });

    allNavLinks.forEach(function (link) {
      link.classList.remove('active');
      if (link.getAttribute('href') === '#' + currentSection) {
        link.classList.add('active');
      }
    });
  }

  window.addEventListener('scroll', highlightNavLink, { passive: true });

  /* ===== Smooth Scroll for Anchor Links ===== */
  document.querySelectorAll('a[href^="#"]').forEach(function (anchor) {
    anchor.addEventListener('click', function (e) {
      const targetId = this.getAttribute('href');

      if (targetId === '#' || targetId === '#home') {
        e.preventDefault();
        window.scrollTo({ top: 0, behavior: 'smooth' });
        return;
      }

      const targetElement = document.querySelector(targetId);
      if (targetElement) {
        e.preventDefault();
        const offset = 75;
        const targetPosition =
          targetElement.getBoundingClientRect().top + window.scrollY - offset;
        window.scrollTo({ top: targetPosition, behavior: 'smooth' });
      }
    });
  });

  /* ===== Subtle Parallax on Hero Background Elements ===== */
  const heroSection = document.querySelector('.hero-section');

  if (heroSection && window.matchMedia('(min-width: 992px)').matches) {
    const heroCards = document.querySelectorAll('.hero-card');

    window.addEventListener('scroll', function () {
      const scrolled = window.scrollY;
      if (scrolled < window.innerHeight) {
        heroCards.forEach(function (card, index) {
          const speed = index === 0 ? 0.15 : 0.25;
          card.style.transform = 'translateY(' + scrolled * speed + 'px)';
        });
      }
    }, { passive: true });
  }
})();
