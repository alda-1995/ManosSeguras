const tabs = document.querySelectorAll('.tabs-items');
const tabContents = document.querySelectorAll('.tabs-content');

tabs.forEach(tab => {
    tab.addEventListener('click', () => {
        const target = document.getElementById(tab.dataset.tab);
        tabContents.forEach(content => content.classList.add('hidden'));
        target.classList.remove('hidden');
    });
});