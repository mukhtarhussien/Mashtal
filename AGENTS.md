# AGENTS.md --- Mashatal Family Nursery

## 1. Project mission

Build a polished, reliable, Arabic-first online shop for a family
nursery. The business sells:

-   Plants, trees, and flowers.
-   Natural honey.
-   Apple cider vinegar.
-   Natural oils.

The nursery and plants are the primary identity of the business. The
other natural products are secondary product lines and must not dominate
the first impression.

The site must be usable on mobile first, then tablet and desktop. Arabic
is the primary language and the default layout is RTL.

## 2. Mandatory working rules

1.  **Inspect before changing.** Read the existing project structure,
    relevant source files, configuration, and tests before making
    changes. Do not assume the repository is empty or replace existing
    work.
2.  **Preserve existing work.** Check `git status` and inspect the
    current diff before editing. Never overwrite, revert, delete, or
    reformat unrelated user changes.
3.  **Stay within the requested scope.** Implement only the requested
    feature or fix. Do not add speculative features, redesign unrelated
    screens, rename unrelated files, or refactor neighboring modules.
4.  **No unrelated cleanup.** Do not change formatting, naming,
    dependencies, architecture, or code style unless required for the
    requested task.
5.  **Do not invent requirements.** If a necessary product, business, or
    technical decision is unknown, inspect the project first. If it
    remains unclear and materially affects implementation, ask one
    concise question rather than guessing.
6.  **Explain changes precisely.** At the end, report what changed,
    which files changed, what checks were run, and any remaining issue.
    Do not claim a test passed unless it was actually run.
7.  **Prefer small, reviewable changes.** Make the smallest coherent
    implementation that solves the task.
8.  **Do not silently remove functionality.** Before changing or
    removing existing behavior, establish that it conflicts with an
    explicit requirement. Otherwise preserve it.
9.  **No fake data in production.** Clearly isolate seed/demo data.
    Never present placeholder prices, stock, reviews, origin claims, or
    product certifications as real.
10. **No destructive commands or migrations without a reason.** Never
    drop databases, reset branches, delete user data, or run destructive
    migrations unless the user explicitly requests it and the impact is
    clear.

## 3. Bug-fix mode --- highest priority

When the user asks to fix an error or bug, switch to **BUG-FIX MODE**:

1.  Identify the exact reported failure and its reproduction path.
2.  Trace the failure to its direct cause before editing.
3.  Make the narrowest change that fixes that cause.
4.  Add or update a focused regression test when practical.
5.  Run the smallest relevant test/build command, then broader checks
    only if needed.
6.  Report the root cause and the exact fix.

### Strict bug-fix boundaries

-   Do **not** turn a bug fix into a refactor.
-   Do **not** redesign the UI while fixing backend behavior, or vice
    versa.
-   Do **not** modify unrelated files "while you are here."
-   Do **not** rename variables, reorganize folders, replace libraries,
    or change architecture unless the bug cannot reasonably be fixed
    without it.
-   Do **not** reformat entire files for a one-line fix.
-   Do **not** add abstractions or dependencies for a localized issue.
-   Do **not** change database schema or data unless the root cause
    requires it.
-   Do **not** suppress exceptions, disable validation, weaken
    authorization, or hide errors just to make the failure disappear.
-   If the root cause is uncertain, gather evidence first. Do not make
    speculative edits.
-   If the requested fix reveals a separate issue, report it separately
    and leave it untouched unless the user asks for it.

**Definition of a successful bug fix:** the reported failure is
corrected, relevant tests/checks pass, and unrelated behavior and files
remain unchanged.

## 4. Product and experience requirements

### Homepage

The homepage must communicate "family nursery" and "plants" immediately.

-   Lead with plants, trees, flowers, and the nursery atmosphere.
-   Use one strong, authentic botanical hero image where available.
-   Keep the first viewport calm and uncluttered: brand/header, one
    clear headline, a short supporting line, and one primary action.
-   The primary action should invite exploration, for example: **استكشف
    النباتات** or **استكشف منتجاتنا**.
-   Avoid a large grid of products, prices, promotional banners, feature
    cards, or multiple competing calls to action in the first viewport.
-   Do not show honey, apple cider vinegar, or natural oils as hero
    content or homepage product cards.
-   Do not expose the natural-products range on the homepage merely to
    advertise it. It should be discoverable through a deliberate
    navigation action.

### Discovery and catalog

-   The plant catalog is the default product-discovery experience.
-   Provide clear search and useful plant categories/filters where the
    data supports them.
-   Natural products must remain hidden from the default plant catalog
    view.
-   Reveal the natural-products section only after the visitor
    explicitly selects its navigation item/button, such as **المنتجات
    الطبيعية**.
-   Inside that section, provide distinct categories for:
    -   العسل الطبيعي
    -   خل التفاح
    -   الزيوت الطبيعية
-   Do not make visitors guess where products are. The navigation label
    should be understandable once they choose to explore it.
-   Search results must respect the active catalog scope. Do not
    unexpectedly mix natural products into plant-only browsing.

### Product listing

Product cards should be restrained and consistent. Show only information
useful for choosing a product:

-   Product image.
-   Product name.
-   Price, when configured.
-   Availability, when relevant.
-   A clear action to open details.

Do not fabricate ratings, testimonials, discounts, stock counts, or
badges.

### Product details

A product details page should support:

-   Product images.
-   Name and price.
-   Description.
-   Relevant specifications such as size, volume, plant care,
    ingredients, origin, or production method when those facts are
    provided by the business.
-   Availability.
-   Quantity selection and add-to-cart action.

Use a product-type-aware details layout where necessary. Plant care
information belongs to plants; ingredients and volume belong to packaged
goods.

**Health and product claims:** Do not invent medical, therapeutic,
weight-loss, disease-prevention, or other health claims for honey,
vinegar, or oils. Only display claims supplied and verified by the
business and appropriate for the product. Prefer factual descriptions of
ingredients, origin, size, and production method.

### Cart and orders

-   Provide a usable cart with quantity updates and item removal.
-   Calculate totals on the server; do not trust client-submitted
    prices.
-   Keep order details clear before submission.
-   Support sending the order to the business through WhatsApp, using a
    configurable business phone number.
-   Encode WhatsApp message content safely.
-   Do not hardcode a made-up phone number.
-   Do not claim an order is confirmed merely because WhatsApp opened.
    Make the handoff state clear.

### Admin

Provide an authenticated administration area for authorized staff to
manage:

-   Products and categories.
-   Product images.
-   Prices and availability/stock.
-   Product visibility and featured status.
-   Orders and their statuses.

Protect all admin routes and mutations with server-side authorization.
Hiding admin links in the UI is not authorization.

## 5. Visual design direction

Use a calm, natural, editorial style rather than a crowded conventional
marketplace.

-   Palette: warm cream/off-white, deep botanical green, and restrained
    natural neutrals.
-   Use whitespace deliberately.
-   Establish one clear visual focal point per section.
-   Keep typography readable on small screens and support Arabic RTL
    correctly.
-   Use consistent spacing, radii, image ratios, and button styles.
-   Avoid excessive leaf decorations, repeated icons, gradients,
    shadows, badges, and ornamental dividers.
-   Avoid showing too many sections in the first mobile viewport.
-   Use real nursery/product photography supplied by the user when
    available. Do not invent product packaging or imply generated
    imagery is an authentic product photo.
-   Do not copy the mockup literally if it harms usability. Treat the
    supplied visual direction as a reference, not permission to add
    clutter.

## 6. Technical direction

The required backend platform is **ASP.NET Core with C#**.

Preferred architecture for a new implementation:

-   ASP.NET Core MVC with Razor for the server-rendered UI unless the
    existing repository already has a deliberate frontend architecture.
-   PostgreSQL for persistent data.
-   Entity Framework Core for data access.
-   ASP.NET Core Identity or an equivalent established authentication
    mechanism for admin access.
-   A modular monolith. Do not introduce microservices for this project.

If the repository already contains a working architecture, inspect it
and preserve it unless the user explicitly asks for a migration. Do not
introduce React, Next.js, a separate API, or additional infrastructure
without a concrete requirement.

Keep responsibilities separated sensibly:

-   Domain/business rules.
-   Application/use-case logic where complexity warrants it.
-   Infrastructure/database and external integrations.
-   Web/UI and HTTP concerns.

Avoid creating layers and abstractions that add no practical value to
the current scope.

## 7. Data and reliability

-   Use database constraints and server-side validation for important
    fields.
-   Store money using an appropriate decimal type, never floating-point.
-   Store image references safely; validate uploaded file type and size.
-   Use parameterized database access through EF Core.
-   Keep secrets and connection strings out of source control.
-   Provide configuration through environment variables or user secrets.
-   Use migrations for schema changes; review generated migrations
    before applying them.
-   Handle missing images, empty catalogs, unavailable products, and
    network failures gracefully.
-   Keep logs useful and avoid logging passwords, tokens, or sensitive
    customer data.

## 8. Accessibility and responsive behavior

-   Build mobile-first and test narrow viewport widths.
-   Ensure RTL direction is correct for layout, forms, breadcrumbs, and
    controls.
-   Use semantic HTML and accessible labels.
-   Ensure keyboard focus is visible.
-   Maintain readable contrast and comfortable touch targets.
-   Do not communicate state by color alone.
-   Respect reduced-motion preferences if animations are used.

## 9. Testing and verification

For each task:

-   Run relevant unit/integration tests where available.
-   Run the build after code changes.
-   Test the affected flow at a mobile viewport when UI changes are
    involved.
-   Verify authorization for admin actions.
-   Verify price and order calculations on the server.
-   For bug fixes, verify the original reproduction path is fixed and
    check that unrelated paths still work.

If a command cannot run because a dependency, service, or environment is
unavailable, report that exact limitation instead of claiming success.

## 10. Git and delivery discipline

-   Do not commit, push, deploy, or publish unless explicitly asked.
-   Do not discard user changes.
-   Do not rewrite Git history.
-   Keep the final summary concise and factual:
    -   Implemented.
    -   Files changed.
    -   Tests/builds run and results.
    -   Known limitations or decisions requiring the user's input.

## 11. Definition of done

A task is complete only when:

-   It satisfies the user's explicit request.
-   It follows the existing project conventions unless a change was
    necessary.
-   It does not introduce unrelated changes.
-   Relevant checks have been run or their blockers are clearly
    reported.
-   The final response accurately describes the work performed.
