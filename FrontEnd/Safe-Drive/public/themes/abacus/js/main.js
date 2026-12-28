/* ===========================================================================
   Abacus — main.js · vanilla JS only, guard-claused inits
   =========================================================================== */
(function () {
  "use strict";

  var reduceMotion = window.matchMedia &&
    window.matchMedia("(prefers-reduced-motion: reduce)").matches;

  /* ---------- sticky header shadow ---------- */
  function initStickyHeader() {
    var header = document.querySelector(".site-header");
    if (!header) return;
    var onScroll = function () {
      header.classList.toggle("is-stuck", window.scrollY > 8);
    };
    onScroll();
    window.addEventListener("scroll", onScroll, { passive: true });
  }

  /* ---------- mobile nav ---------- */
  function initMobileNav() {
    var toggle = document.querySelector(".nav-toggle");
    var panel = document.getElementById("mobileNav");
    if (!toggle || !panel) return;

    var close = function () {
      toggle.setAttribute("aria-expanded", "false");
      toggle.setAttribute("aria-label", "Open menu");
      panel.classList.remove("open");
      document.body.style.overflow = "";
    };
    var open = function () {
      toggle.setAttribute("aria-expanded", "true");
      toggle.setAttribute("aria-label", "Close menu");
      panel.classList.add("open");
      document.body.style.overflow = "hidden";
    };

    toggle.addEventListener("click", function () {
      if (toggle.getAttribute("aria-expanded") === "true") close();
      else open();
    });
    panel.addEventListener("click", function (e) {
      if (e.target.closest("a")) close();
    });
    document.addEventListener("keydown", function (e) {
      if (e.key === "Escape") close();
    });
    window.addEventListener("resize", function () {
      if (window.innerWidth > 860) close();
    });
  }

  /* ---------- smooth scroll (respect reduced motion) ---------- */
  function initSmoothScroll() {
    var links = document.querySelectorAll('a[href^="#"]');
    Array.prototype.forEach.call(links, function (link) {
      link.addEventListener("click", function (e) {
        var id = link.getAttribute("href");
        if (!id || id === "#" || id.length < 2) return;
        var target = document.querySelector(id);
        if (!target) return;
        e.preventDefault();
        var top = target.getBoundingClientRect().top + window.scrollY - 78;
        window.scrollTo({ top: top, behavior: reduceMotion ? "auto" : "smooth" });
      });
    });
  }

  /* ---------- scroll reveal ---------- */
  function initReveal() {
    var els = document.querySelectorAll(".reveal");
    if (!els.length) return;
    if (reduceMotion || !("IntersectionObserver" in window)) {
      Array.prototype.forEach.call(els, function (el) { el.classList.add("in"); });
      return;
    }
    var io = new IntersectionObserver(function (entries) {
      entries.forEach(function (entry) {
        if (entry.isIntersecting) {
          entry.target.classList.add("in");
          io.unobserve(entry.target);
        }
      });
    }, { threshold: 0.14, rootMargin: "0px 0px -8% 0px" });
    Array.prototype.forEach.call(els, function (el) { io.observe(el); });
  }

  /* ---------- animated stat counters ---------- */
  function initCounters() {
    var nodes = document.querySelectorAll("[data-count]");
    if (!nodes.length) return;

    var format = function (node, value) {
      var decimals = parseInt(node.getAttribute("data-decimals") || "0", 10);
      var prefix = node.getAttribute("data-prefix") || "";
      var suffix = node.getAttribute("data-suffix") || "";
      var num = decimals > 0 ? value.toFixed(decimals) : Math.round(value).toLocaleString("en-US");
      return prefix + num + suffix;
    };

    var run = function (node) {
      var target = parseFloat(node.getAttribute("data-count"));
      if (isNaN(target)) return;
      if (reduceMotion) { node.textContent = format(node, target); return; }
      var dur = 1400, start = null;
      var step = function (ts) {
        if (start === null) start = ts;
        var p = Math.min((ts - start) / dur, 1);
        var eased = 1 - Math.pow(1 - p, 3);
        node.textContent = format(node, target * eased);
        if (p < 1) requestAnimationFrame(step);
        else node.textContent = format(node, target);
      };
      requestAnimationFrame(step);
    };

    if (!("IntersectionObserver" in window)) {
      Array.prototype.forEach.call(nodes, function (n) { run(n); });
      return;
    }
    var io = new IntersectionObserver(function (entries) {
      entries.forEach(function (entry) {
        if (entry.isIntersecting) { run(entry.target); io.unobserve(entry.target); }
      });
    }, { threshold: 0.6 });
    Array.prototype.forEach.call(nodes, function (n) { io.observe(n); });
  }

  /* ---------- product tour tabs ---------- */
  function initTabs() {
    var tablist = document.querySelector('[role="tablist"]');
    if (!tablist) return;
    var tabs = Array.prototype.slice.call(tablist.querySelectorAll('[role="tab"]'));
    if (!tabs.length) return;

    var activate = function (tab) {
      tabs.forEach(function (t) {
        var selected = t === tab;
        t.setAttribute("aria-selected", selected ? "true" : "false");
        t.tabIndex = selected ? 0 : -1;
        var panel = document.getElementById(t.getAttribute("aria-controls"));
        if (panel) {
          panel.classList.toggle("active", selected);
          if (selected) panel.removeAttribute("hidden");
          else panel.setAttribute("hidden", "");
        }
      });
    };

    tabs.forEach(function (tab, i) {
      tab.addEventListener("click", function () { activate(tab); });
      tab.addEventListener("keydown", function (e) {
        var idx = null;
        if (e.key === "ArrowRight") idx = (i + 1) % tabs.length;
        else if (e.key === "ArrowLeft") idx = (i - 1 + tabs.length) % tabs.length;
        else if (e.key === "Home") idx = 0;
        else if (e.key === "End") idx = tabs.length - 1;
        if (idx === null) return;
        e.preventDefault();
        activate(tabs[idx]);
        tabs[idx].focus();
      });
    });
  }

  /* ---------- pricing monthly/annual toggle ---------- */
  function initPricingToggle() {
    var toggle = document.getElementById("billToggle");
    if (!toggle) return;
    var amounts = document.querySelectorAll(".p-amt");
    var billed = document.querySelectorAll(".p-billed");
    var lblMonth = document.getElementById("lbl-month");
    var lblYear = document.getElementById("lbl-year");

    var apply = function (annual) {
      Array.prototype.forEach.call(amounts, function (el) {
        var v = el.getAttribute(annual ? "data-annual" : "data-monthly");
        if (v != null) el.textContent = v;
      });
      Array.prototype.forEach.call(billed, function (el) {
        var v = el.getAttribute(annual ? "data-billed-annual" : "data-billed-monthly");
        if (v != null) el.textContent = v;
      });
      if (lblMonth) lblMonth.classList.toggle("on", !annual);
      if (lblYear) lblYear.classList.toggle("on", annual);
      toggle.setAttribute("aria-checked", annual ? "true" : "false");
    };

    toggle.addEventListener("click", function () {
      apply(toggle.getAttribute("aria-checked") !== "true");
    });
    toggle.addEventListener("keydown", function (e) {
      if (e.key === " " || e.key === "Enter") {
        e.preventDefault();
        apply(toggle.getAttribute("aria-checked") !== "true");
      }
    });
  }

  /* ---------- CTA email validation ---------- */
  function initCtaForm() {
    var form = document.getElementById("ctaForm");
    if (!form) return;
    var input = document.getElementById("ctaEmail");
    var msg = document.getElementById("ctaMsg");
    var re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    form.addEventListener("submit", function (e) {
      e.preventDefault();
      if (!input) return;
      var val = input.value.trim();
      if (!re.test(val)) {
        input.classList.add("invalid");
        input.setAttribute("aria-invalid", "true");
        if (msg) { msg.textContent = "Please enter a valid work email."; msg.className = "cta-msg err"; }
        input.focus();
        return;
      }
      input.classList.remove("invalid");
      input.removeAttribute("aria-invalid");
      if (msg) {
        msg.textContent = "Thanks, the address looks right. This is a demo form, so nothing was sent.";
        msg.className = "cta-msg ok";
      }
      form.reset();
    });

    if (input) {
      input.addEventListener("input", function () {
        if (input.classList.contains("invalid") && re.test(input.value.trim())) {
          input.classList.remove("invalid");
          input.removeAttribute("aria-invalid");
          if (msg) { msg.textContent = ""; msg.className = "cta-msg"; }
        }
      });
    }
  }

  /* ---------- Chart.js charts (optional dependency) ---------- */
  function initCharts() {
    if (typeof window.Chart === "undefined") return;
    var css = getComputedStyle(document.documentElement);
    var brand = (css.getPropertyValue("--brand") || "#2E50E6").trim();
    var peri = (css.getPropertyValue("--peri") || "#7C93F4").trim();
    var marigold = (css.getPropertyValue("--marigold") || "#F2A63B").trim();
    var pos = (css.getPropertyValue("--pos") || "#1F9D6B").trim();
    var line = "rgba(20,24,43,.08)";
    Chart.defaults.font.family = "Figtree, system-ui, sans-serif";
    Chart.defaults.animation = reduceMotion ? false : { duration: 900 };

    var hero = document.getElementById("heroChart");
    if (hero && hero.getContext && !hero.dataset.drawn) {
      hero.dataset.drawn = "1";
      new Chart(hero.getContext("2d"), {
        type: "bar",
        data: {
          labels: ["Jan", "Feb", "Mar", "Apr", "May", "Jun"],
          datasets: [
            { label: "Revenue", data: [31, 36, 34, 41, 45, 48], backgroundColor: brand, borderRadius: 4, barPercentage: 0.62, categoryPercentage: 0.62 },
            { label: "Expenses", data: [19, 21, 18, 22, 20, 21], backgroundColor: marigold, borderRadius: 4, barPercentage: 0.62, categoryPercentage: 0.62 }
          ]
        },
        options: {
          responsive: true, maintainAspectRatio: false,
          plugins: { legend: { display: false }, tooltip: { enabled: true } },
          scales: {
            x: { grid: { display: false }, ticks: { color: "#878CA1", font: { size: 9 } } },
            y: { display: false, grid: { color: line }, beginAtZero: true }
          }
        }
      });
    }

    var rep = document.getElementById("reportChart");
    if (rep && rep.getContext && !rep.dataset.drawn) {
      rep.dataset.drawn = "1";
      new Chart(rep.getContext("2d"), {
        type: "doughnut",
        data: {
          labels: ["Payroll", "Software", "Marketing", "Office"],
          datasets: [{ data: [46, 22, 20, 12], backgroundColor: [brand, peri, marigold, pos], borderWidth: 0 }]
        },
        options: {
          responsive: true, maintainAspectRatio: false, cutout: "62%",
          plugins: { legend: { display: false }, tooltip: { enabled: true } }
        }
      });
    }
  }

  /* ---------- boot ---------- */
  function boot() {
    initStickyHeader();
    initMobileNav();
    initSmoothScroll();
    initReveal();
    initCounters();
    initTabs();
    initPricingToggle();
    initCtaForm();
    initCharts();
  }

  if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", boot);
  } else {
    boot();
  }

  /* Chart.js loads with defer; if it wasn't ready at boot, draw any pending charts now */
  window.addEventListener("load", initCharts);
})();
