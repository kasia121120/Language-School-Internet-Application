(() => {
  const inputs = document.querySelectorAll("[data-table-search]");
  if (!inputs.length) return;

  inputs.forEach((input) => {
    const targetSelector = input.getAttribute("data-target");
    const table = targetSelector ? document.querySelector(targetSelector) : null;
    if (!table) return;

    input.addEventListener("input", () => {
      const value = input.value.trim().toLowerCase();
      const rows = table.querySelectorAll("tbody tr");
      rows.forEach((row) => {
        const text = row.textContent?.toLowerCase() ?? "";
        row.style.display = text.includes(value) ? "" : "none";
      });
    });
  });
})();

(() => {
  const rows = document.querySelectorAll("[data-row-link]");
  if (!rows.length) return;

  rows.forEach((row) => {
    const href = row.getAttribute("data-row-link");
    if (!href) return;

    row.addEventListener("click", (event) => {
      const interactive = event.target.closest("a, button, input, select, textarea, label");
      if (interactive) return;
      window.location.href = href;
    });

    row.addEventListener("keydown", (event) => {
      if (event.key === "Enter" || event.key === " ") {
        event.preventDefault();
        row.click();
      }
    });
  });
})();

(() => {
  const startSelects = document.querySelectorAll("[data-time-start]");
  if (!startSelects.length) return;

  const pad = (value) => String(value).padStart(2, "0");
  const toMinutes = (time) => {
    if (!time) return null;
    const [h, m] = time.split(":").map(Number);
    if (Number.isNaN(h) || Number.isNaN(m)) return null;
    return h * 60 + m;
  };
  const toTime = (minutes) => `${pad(Math.floor(minutes / 60))}:${pad(minutes % 60)}`;

  const buildStartOptions = (select) => {
    select.innerHTML = "";
    const placeholder = document.createElement("option");
    placeholder.value = "";
    placeholder.textContent = "Wybierz godzinę";
    select.append(placeholder);

    for (let hour = 8; hour <= 20; hour += 1) {
      const option = document.createElement("option");
      option.value = `${pad(hour)}:00`;
      option.textContent = `${pad(hour)}:00`;
      select.append(option);
    }
  };

  const buildEndOptions = (select, startValue) => {
    select.innerHTML = "";
    const placeholder = document.createElement("option");
    placeholder.value = "";
    placeholder.textContent = "Wybierz godzinę";
    select.append(placeholder);

    const startMinutes = toMinutes(startValue);
    if (startMinutes === null) {
      return;
    }

    [60, 90].forEach((delta) => {
      const option = document.createElement("option");
      option.value = toTime(startMinutes + delta);
      option.textContent = option.value;
      select.append(option);
    });
  };

  const groups = new Map();
  document.querySelectorAll("[data-time-group]").forEach((element) => {
    const group = element.getAttribute("data-time-group");
    if (!group) return;
    const entry = groups.get(group) ?? {};
    if (element.hasAttribute("data-time-start")) {
      entry.start = element;
    }
    if (element.hasAttribute("data-time-end")) {
      entry.end = element;
    }
    groups.set(group, entry);
  });

  groups.forEach(({ start, end }) => {
    if (!start || !end) return;

    buildStartOptions(start);
    const initialStart = start.getAttribute("data-initial") ?? "";
    if (initialStart) {
      start.value = initialStart;
    }

    buildEndOptions(end, start.value);
    const initialEnd = end.getAttribute("data-initial") ?? "";
    if (initialEnd) {
      const option = Array.from(end.options).find((o) => o.value === initialEnd);
      if (option) {
        end.value = initialEnd;
      }
    }

    start.addEventListener("change", () => {
      buildEndOptions(end, start.value);
    });
  });
})();

(() => {
  const validator = window.jQuery?.validator;
  if (!validator) return;

  validator.messages.required = "To pole jest obowiązkowe.";
  validator.messages.number = "Wpisz poprawną wartość.";
  validator.messages.email = "Wpisz poprawny adres e-mail.";
})();

(() => {
  const tables = document.querySelectorAll("table.table");
  if (!tables.length) return;

  const normalize = (value) => (value ?? "").toString().trim();
  const isEmpty = (value) => value === "" || value === "-" || value === "—";

  const parseNumber = (value) => {
    const normalized = value.replace(/\s/g, "").replace(",", ".");
    const num = Number(normalized);
    return Number.isNaN(num) ? null : num;
  };

  const parseDate = (value) => {
    if (!value) return null;
    const isoMatch = value.match(/^(\d{4})-(\d{2})-(\d{2})$/);
    if (isoMatch) {
      return new Date(`${isoMatch[1]}-${isoMatch[2]}-${isoMatch[3]}T00:00:00`);
    }
    const plMatch = value.match(/^(\d{2})\.(\d{2})\.(\d{4})$/);
    if (plMatch) {
      return new Date(`${plMatch[3]}-${plMatch[2]}-${plMatch[1]}T00:00:00`);
    }
    return null;
  };

  const compareValues = (a, b) => {
    if (isEmpty(a) && isEmpty(b)) return 0;
    if (isEmpty(a)) return 1;
    if (isEmpty(b)) return -1;

    const numA = parseNumber(a);
    const numB = parseNumber(b);
    if (numA !== null && numB !== null) {
      return numA - numB;
    }

    const dateA = parseDate(a);
    const dateB = parseDate(b);
    if (dateA && dateB) {
      return dateA - dateB;
    }

    return a.localeCompare(b, "pl", { sensitivity: "base" });
  };

  tables.forEach((table) => {
    const headRow = table.tHead?.rows?.[0];
    const body = table.tBodies?.[0];
    if (!headRow || !body) return;

    const headers = Array.from(headRow.cells);
    headers.forEach((th, index) => {
      if (th.getAttribute("data-no-sort") === "true") return;
      th.classList.add("is-sortable");
      th.setAttribute("title", "Sortuj");
      th.setAttribute("role", "button");

      let direction = 1;
      th.addEventListener("click", () => {
        const rows = Array.from(body.rows).map((row, originalIndex) => ({
          row,
          originalIndex,
          value: normalize(row.cells[index]?.textContent)
        }));

        rows.sort((x, y) => {
          const result = compareValues(x.value, y.value);
          return result === 0 ? x.originalIndex - y.originalIndex : result * direction;
        });

        rows.forEach(({ row }) => body.append(row));
        direction *= -1;
      });
    });
  });
})();

(() => {
  const searchInput = document.querySelector(".side__searchInput");
  if (!searchInput) return;

  const items = Array.from(document.querySelectorAll(".side__item"));
  const sections = Array.from(document.querySelectorAll(".side__sectionLabel"));

  const applyFilter = (query) => {
    const needle = query.trim().toLowerCase();
    items.forEach((item) => {
      const text = item.textContent?.toLowerCase() ?? "";
      item.style.display = !needle || text.includes(needle) ? "" : "none";
    });

    sections.forEach((section) => {
      const nextItems = items.filter(
        (item) => item.compareDocumentPosition(section) & Node.DOCUMENT_POSITION_FOLLOWING
      );
      const sectionHasVisible = nextItems.some((item) => item.style.display !== "none");
      section.style.display = sectionHasVisible ? "" : "none";
    });
  };

  searchInput.addEventListener("input", () => {
    applyFilter(searchInput.value);
  });
})();

(() => {
  const logoutLink = document.querySelector(".js-logout");
  if (!logoutLink) return;

  logoutLink.addEventListener("click", (event) => {
    event.preventDefault();
    const confirmed = window.confirm("Czy na pewno chcesz się wylogować?");
    if (!confirmed) return;
    const target = logoutLink.getAttribute("href") || "/";
    window.location.href = target;
  });
})();
