const SCROLL_KEY = 'keepScroll';
const savedScroll = sessionStorage.getItem(SCROLL_KEY);
if (savedScroll !== null) {
    sessionStorage.removeItem(SCROLL_KEY);
    window.scrollTo({ top: Number(savedScroll), behavior: 'instant' });
}

function rememberScroll() {
    sessionStorage.setItem(SCROLL_KEY, window.scrollY);
}

document.querySelectorAll('.navbar-burger').forEach(burger => {
    burger.addEventListener('click', () => {
        burger.classList.toggle('is-active');
        document.getElementById(burger.dataset.target).classList.toggle('is-active');
    });
});

document.querySelectorAll('.toast-area .notification').forEach(note => {
    note.querySelector('.delete')?.addEventListener('click', () => note.remove());
    setTimeout(() => note.remove(), 4000);
});

document.addEventListener('click', event => {
    const opener = event.target.closest('[data-open-modal]');
    if (opener) {
        const modal = document.getElementById(opener.dataset.openModal);
        const form = modal.querySelector('form');

        form.reset();
        form.querySelectorAll('[data-default]').forEach(field => field.value = field.dataset.default);

        if (opener.dataset.values) {
            const values = JSON.parse(opener.dataset.values);
            for (const [name, value] of Object.entries(values)) {
                form.querySelectorAll(`[name="${name}"]`).forEach(field => {
                    if (field.type === 'checkbox') {
                        field.checked = Array.isArray(value)
                            ? value.map(String).includes(field.value)
                            : Boolean(value);
                    } else {
                        field.value = value ?? '';
                    }
                });
            }
        }

        const title = modal.querySelector('[data-modal-title]');
        if (title && opener.dataset.title) title.textContent = opener.dataset.title;

        modal.classList.add('is-active');
        return;
    }

    const closer = event.target.closest('[data-close-modal]');
    if (closer) {
        closer.closest('.modal').classList.remove('is-active');
    }
});

document.addEventListener('submit', event => {
    const message = event.target.dataset.confirm;
    if (message && !confirm(message)) {
        event.preventDefault();
    }
});

document.addEventListener('submit', event => {
    if (!event.defaultPrevented &&
        (event.target.method === 'post' || event.target.hasAttribute('data-keep-scroll'))) {
        rememberScroll();
    }
});

document.addEventListener('click', event => {
    if (event.target.closest('a[data-keep-scroll]')) {
        rememberScroll();
    }
});

document.addEventListener('change', event => {
    if (event.target.matches('[data-autosubmit]')) {
        event.target.form.requestSubmit();
    }
});

document.addEventListener('click', event => {
    const button = event.target.closest('[data-toggle]');
    if (button) {
        document.getElementById(button.dataset.toggle).classList.toggle('is-hidden');
        button.classList.toggle('is-primary');
    }
});

const tabLinks = document.querySelectorAll('.admin-tabs a[href^="#"]');
if (tabLinks.length > 0) {
    tabLinks.forEach(link => {
        link.addEventListener('click', event => {
            event.preventDefault();
            document.querySelector(link.getAttribute('href'))
                .scrollIntoView({ behavior: 'smooth' });
        });
    });

    const observer = new IntersectionObserver(entries => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                tabLinks.forEach(link => link.parentElement.classList.toggle(
                    'is-active', link.getAttribute('href') === '#' + entry.target.id));
            }
        });
    }, { rootMargin: '-40% 0px -55% 0px' });

    document.querySelectorAll('.admin-section').forEach(section => observer.observe(section));
}