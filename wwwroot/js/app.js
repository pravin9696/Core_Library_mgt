
// Simple client-side helpers: search, pagination, form validation
(function () {
  'use strict';

  // Global search: filters any table on current page
  const globalSearch = document.getElementById('globalSearch');
  if (globalSearch) {
    globalSearch.addEventListener('input', function () {
      const q = this.value.toLowerCase();
      document.querySelectorAll('table tbody tr').forEach(tr => {
        tr.style.display = tr.innerText.toLowerCase().includes(q) ? '' : 'none';
      });
    });
  }

  // Books page search and category filter
  const bookSearch = document.getElementById('bookSearch');
  const categoryFilter = document.getElementById('categoryFilter');
  function filterBooks() {
    const q = (bookSearch?.value || '').toLowerCase();
    const cat = categoryFilter?.value || '';
    document.querySelectorAll('#booksTable tbody tr').forEach(tr => {
      const rowText = tr.innerText.toLowerCase();
      const rowCat = tr.children[3]?.innerText || '';
      const match = rowText.includes(q) && (cat === '' || rowCat === cat);
      tr.style.display = match ? '' : 'none';
    });
  }
  if (bookSearch) bookSearch.addEventListener('input', filterBooks);
  if (categoryFilter) categoryFilter.addEventListener('change', filterBooks);

  // Bootstrap form validation styling
  Array.from(document.querySelectorAll('.needs-validation')).forEach(form => {
    form.addEventListener('submit', event => {
      if (!form.checkValidity()) {
        event.preventDefault(); event.stopPropagation();
      }
      form.classList.add('was-validated');
    }, false);
  });

  // Dummy pagination builder (non-functional placeholder)
  function buildPagination(id) {
    const ul = document.getElementById(id);
    if (!ul) return;
    ul.innerHTML = `
      <li class="page-item disabled"><a class="page-link" href="#">Prev</a></li>
      <li class="page-item active"><a class="page-link" href="#">1</a></li>
      <li class="page-item"><a class="page-link" href="#">2</a></li>
      <li class="page-item"><a class="page-link" href="#">3</a></li>
      <li class="page-item"><a class="page-link" href="#">Next</a></li>
    `;
  }
  buildPagination('booksPagination');
  buildPagination('membersPagination');
})();
