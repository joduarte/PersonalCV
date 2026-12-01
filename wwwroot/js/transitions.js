window.pageTransition = {
    leave() {
        const page = document.querySelector('.page-enter');
        const reduced = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
        if (!page || reduced) return Promise.resolve();
        page.classList.add('leaving');
        return new Promise(resolve => setTimeout(resolve, 180));
    }
};