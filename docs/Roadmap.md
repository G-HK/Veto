# Veto component roadmap

Every component Veto might want, with its current state. This is a discussion
document - nothing here is committed to until we talk it through.

**Status key:** `done` shipped and tested · `stub` file exists, no real API ·
`planned` agreed, not started · `idea` worth discussing

Each `done` component satisfies the checklist in [Contributing.md](Contributing.md):
derives from a Veto base class, splats attributes, carries `data-testid`, scoped CSS
built only from `--veto-*` tokens, ARIA + keyboard, a demo page section, and
Playwright specs.

---

## 1. Foundation

| Component | Status | Notes |
|---|---|---|
| `IVetoComponent` / `VetoComponentBase` / `VetoInputBase<T>` | **done** | The shared contract. `VetoComponentCore` holds the one implementation both bases delegate to. Beyond `Class`, `Style`, `Id`, `TestId`, `Visible` and the splat, every component carries the box parameters - `RootWidth`, `RootHeight`, `RootMinWidth`/`RootMaxWidth`, `RootMinHeight`/`RootMaxHeight`, `RootMargin`, `RootPadding`, `RootOverflow`, `RootTop`/`RootRight`/`RootBottom`/`RootLeft`, `RootZIndex` and `RootTooltip` - gathered into `VetoBox` for the same reason `VetoEffects` exists. Emitted before the consumer's own `Style`, so that still wins, and there so the one place a component must be a particular size or stack above something needs no wrapper element. `RootZIndex` or an offset also makes the root `position: relative`, since neither does anything on a static element; a component that positions itself overrides `PositionsItself` so its own `fixed` or `sticky` survives. **The `Root` prefix is not decoration:** Blazor matches parameters by name across the whole inheritance chain, case insensitively, so an unprefixed `Width` on the base collides with `VetoDrawer.Width` and `VetoSkeleton.Width` rather than being overridden by them - the component throws "declares more than one parameter matching the name" on its first render. `new` does not help; there is no hiding a `[Parameter]` from the binder. |
| `CssBuilder` / `StyleBuilder` | **done** | Class and style composition. |
| `VetoSize` / `VetoColor` / `VetoVariant` | **done** | Modifier-class enums. |
| Design tokens (`VetoStyles.css`) | **done** | Light + dark palettes, spacing, radius, type, motion. |
| `Glow` / `Ping` effects | **done** | Parameters on the shared contract, so every component has them: a breathing neon glow and a ring that expands out of the border and fades. Off by default; colour follows the component's own role, then the theme, and can be set per instance. Drawn on a pseudo-element so they never argue with a component's own box-shadow. Both hold still, rather than disappearing, under reduced motion. |

## 2. Theming

| Component | Status | Notes |
|---|---|---|
| `VetoThemeProvider` | **done** | Wraps the app, cascades the active theme, writes `data-veto-theme` on `<html>`. |
| `IVetoThemeService` | **done** | Light / Dark / System, persisted to `localStorage`, reacts to `prefers-color-scheme` changes. |
| `VetoTheme` (palette model) | **done** | C# palette emitted as inline `--veto-*` properties, so apps rebrand without editing library CSS. |
| `VetoThemeToggle` | **done** | Switch, or a Light/System/Dark segmented control. Supersedes the `DarkModeSwitch` stub, which is still present and still a self-contained CSS demo with no API. |
| Anti-flash boot script | **done** | Applies the stored theme before first paint; without it every prerendered page flashes light. |

## 3. Layout

Three tiers. Primitives are the vocabulary; the shell pieces compose into an app
frame; the presets are ready-made page frames built from the other two.

### 3.1 Primitives

The vocabulary every other component and layout is written in. These live in
`Veto/Components/Layout/` - they are components, not page layouts; `Veto/Layouts/` is
reserved for page frames.

| Component | Status | Notes |
|---|---|---|
| `VetoStack` | **done** | Flex row/column, `Gap`, `Align`, `Justify`, `Wrap`. The workhorse - replaces most ad-hoc flex divs. Every library has this (MudStack, RadzenStack, Ant Space, MUI Stack). |
| `VetoGrid` / `VetoGridItem` | **done** | CSS grid, responsive `Columns`, item `Span`. The 12-column row/col system every library ships. |
| `VetoContainer` | **done** | Centered max-width page wrapper, size variants. |
| `VetoCard` | **done** | Padded elevated surface. Two APIs that coexist: the original header/body/footer slots, and composed sections - `VetoCardHeader`, `VetoCardTitle`, `VetoCardDescription`, `VetoCardContent`, `VetoCardFooter`. When sections are used the automatic body wrapper collapses to `display: contents`, which is what lets the sections own their padding and an `<img>` reach the card's edges; the card clips to its own corners so a media image needs no rounding of its own. A KPI tile is a header with the description written before the title. 14 Playwright specs. |
| `VetoDivider` | **done** | Horizontal / vertical rule, optional inline label. |
| `VetoSpacer` | **done** | Flexible gap that pushes siblings apart. |
| `VetoCenter` | idea | Centers a single child on both axes. |
| `VetoAspectRatio` | **done** | Holds a width-to-height `Ratio` (default 16:9) at any width, in Veto.Layout.AspectRatio. Children are stretched over the box so tall content cannot break the ratio; several children stack, for an overlay on an image. `Fit` = Cover, Contain, Fill, None or ScaleDown for `img`/`video`. |
| `VetoScrollArea` | idea | Fixed-height scroll region, styled scrollbars. |
| `VetoSplitter` | idea | Two panes, draggable divider, persisted size. Real JS interop work. |
| `VetoTilt3D` | **done** | Rewritten from the unusable `3dDiv` stub: pointer-tracking 3D tilt with optional glare. Pointer tracked in JS so nothing crosses into .NET per frame; dropped entirely under reduced motion and for coarse pointers. |

### 3.2 App shell pieces

Composable frame, not a monolith - the same decomposition MudBlazor, Radzen and Ant
all settled on, because a single `AppShell` component always needs escape hatches.

| Component | Status | Notes |
|---|---|---|
| `VetoLayout` | **done** | The root frame. Owns the CSS grid that positions header, sidebar, body and footer, and the responsive breakpoint at which the sidebar collapses. |
| `VetoAppBar` | **done** | Top bar. `Height`, `Dense`, `Bordered`, `Elevated`, `Translucent`. |
| `VetoDrawer` | **done** | Side navigation. `Position` Left/Right, collapsible to an icon rail, becomes an overlay drawer below the breakpoint, width persisted. |
| `VetoMainContent` | **done** | Main content region; handles its own scrolling so the frame stays put. |
| `VetoFooter` | **done** | Bottom bar, sticky or static. |


### 3.3 Page-shell presets

Assembled from the above. Opinionated on purpose - an app adopts one and fills slots.

| Component | Status | Notes |
|---|---|---|
| `VetoDockLayout` | **done** | **Your Apple/Windows frame.** Content fills the viewport, `VetoDock` floats over it. Wallpaper slot, optional window chrome. The layout that makes Veto look unlike everything else. |
| `VetoDashboardLayout` | **done** | App shell plus a responsive widget grid. The most-requested shape in any admin library. |
| `VetoDocsLayout` | **done** | Sidebar nav + content + right-hand table of contents. What the Veto demo site itself needs. |
| `VetoCenteredLayout` | planned | One centered card on an empty background - sign-in, 404, onboarding. |
| `VetoBlankLayout` | idea | Header only, no sidebar. Marketing and landing pages. |

### 3.4 Responsive helpers

| Component | Status | Notes |
|---|---|---|
| `VetoBreakpointProvider` | **done** | In Veto.Responsive. Cascades the current `VetoBreakpoint?` (null until measured, e.g. while prerendering) and raises `BreakpointChanged`. One `matchMedia` query per breakpoint, so subscribers re-render only when a breakpoint is crossed. `VetoBreakpoint` moved from Veto.Layouts.Shell to Veto.Core and gained `ExtraSmall` (below 640px; as a drawer breakpoint it means always docked). Not yet: the sidebar, dock and grid reading it - they still respond in CSS. |
| `VetoHidden` | idea | Renders children only above/below a breakpoint. |

## 4. Navigation

| Component | Status | Notes |
|---|---|---|
| `VetoDock` | **done** | **The dock / taskbar navbar.** Floats over content; `Position` = Left / Right / Top / Bottom; macOS-dock hover magnification or flat Windows-taskbar styling; auto-hide with reveal on edge hover; pinned and running items; tooltips on hover. Pairs with `VetoDockLayout`. |
| `VetoNavMenu` | **done** | Vertical nav with sections, icons, badges and active-route matching. What `VetoSidebar` is usually filled with. Takes the underline reveal as an option, applied to the label but answering the whole row. |
| `VetoNavBar` | **done** | Horizontal nav from the same `VetoNavEntry` list as `VetoNavMenu`: inline links at and above `CollapseBelow` (default Medium), a `VetoMenu` below it, switched by a CSS media query. Groups become dropdowns. Section links (`/#services`) are marked `aria-current="true"` while on screen through the scroll-spy now shared with `VetoHandbookToc` (moved into Veto.Navigation); a fragment link is never the current page by its path alone, in `VetoNavMenu` and `VetoLink` too (#45). |
| `VetoLink` | **done** | A bare text link that draws a thin neon underline out from its middle on hover and on keyboard focus alike. `Underline` = None / Reveal / Always, own colour, `Inherit` for links inside prose, and active-route matching so it doubles as a nav link. |
| `VetoAppBarMenu` | **done** | The desktop File/Edit/View bar, in Veto.Menu. Its children are ordinary `VetoMenu`s, drawn as flat titles. WAI-ARIA menubar: one Tab stop, Left/Right between titles (skipping disabled, wrapping) and carrying an open menu along, Down/Enter opens, Escape returns to the title. One menu open at a time, one outside-click scrim for the bar, and with a menu open the pointer slides from title to title (`HoverSwitch`). `Variant` for the bar's surface (Text blends in; Outlined, Filled, Elevated), `Align` Start/Center/End/Stretch, `TitleBackground`, and `VetoAppBarMenuSpacer` to split it into a start and an end group. Not yet: submenus (they need `VetoPopover`), Alt-key mnemonics. |
| `VetoBreadcrumbs` / `VetoBreadcrumb` | **done** | Steps from an `Items` list or as self-registering children, so a step can carry markup of its own. A step is a link only when it has an `Href` - without one it is text, or a button when `OnItemClick` is wired - which is what lets the same component draw a file path or a wizard rather than only navigation. Separator as a character, an icon or a fragment; long trails collapse their middle to an expander. 11 Playwright specs. |
| `VetoTabs` | **done** | `VetoTabs` + `VetoTab` children, bound by `ActiveKey` (a tab's `Key`, else its `Title`, so it survives tabs moving). WAI-ARIA tabs: one Tab stop, arrows between tabs skipping disabled ones and wrapping, Home/End, `ActivateOnFocus` for automatic or manual activation. `Variant` = Underlined, Filled, Soft or Outlined (folder tabs); `Orientation` row or column; `Color`, `Size`, `Icon` per tab. `PanelRendering` = Lazy (visited panels kept, hidden), Active or Eager. Per tab: `HeaderContent` for header markup of its own, `Badge` (a count, read out with the title - e.g. a form's error count on submit) and `Dot`, in `BadgeColor`. Too many tabs scroll sideways. Not yet: closable tabs, an add button, drag to reorder. |
| `VetoMenu` | **done** | Dropdown menu: a trigger button plus composable `VetoMenuItem` / `VetoMenuDivider` / `VetoMenuLabel` children. `OpenOn` = Click or Hover, and hover never becomes the only way in - a click toggles it, Enter and the arrows open it, touch gets the click. `Appearance` switches every item between icon-and-text, icon-only and text-only in one place, icon-only keeping the text as the accessible name and tooltip. Roving focus with wrapping arrows, Home/End, Escape returning focus to the trigger, Tab closing it; items register themselves so they stay ordinary children. Checkable and selected items, destructive styling, shortcut hints, and `Href` items that render real anchors. Positioned in CSS against the trigger - no interop, correct when prerendered, but no collision flip and no escape from an ancestor's `overflow: hidden`, which is what `VetoPopover` is still for. 27 Playwright specs. |
| `VetoPagination` | idea | Page numbers, prev/next, standalone. The pager inside `VetoTable` already does this (fixed-width window, go-to box, rows per page) - extract it from there rather than starting over. |
| `VetoCommandPalette` | idea | Ctrl+K fuzzy command search. |

## 5. Form inputs

All derive from `VetoInputBase<T>`, so they get `@bind-Value`, `EditContext` and
validation for free.

| Component | Status | Notes |
|---|---|---|
| `VetoTextBox<T>` | **done** | Reference implementation. 16 Playwright specs. |
| `VetoButton` | **done** | Variants, colour roles, sizes, start/end icons, loading, full width, rounded. Renders an anchor when given `Href`; a disabled button never does, because a disabled anchor still navigates. |
| `VetoTextArea` | **done** | In Veto.TextBox: a `VetoTextBox<string?>` that is always multiline and auto-grows by default, so label, helper text, validation, clear button, variants and sizes are the text box's own rather than a copy. `AutoGrow` (CSS `field-sizing: content`, measured on input where the browser lacks it) from `Rows` up to `MaxRows` lines, then scrolls; `Resize` = Vertical, None, Horizontal or Both; `ShowCounter` counts with or without a `MaxLength`. `Copyable` (copy to clipboard, confirmed on the button) and `Collapsible` (fold to `CollapsedRows` lines, `@bind-Collapsed`), in the top right corner by default or top left with `ActionsCorner`, always shown or on hover and focus with `ActionsReveal`; `Bordered`, `BorderStyle`, `BorderColor`, `BorderWidth` and `Background` restyle the field (focus and invalid still win); collapsing slides over `CollapseDuration` (measured in JS, since no CSS length is "as tall as the content"). The new parameters also work on `VetoTextBox Multiline`. |
| `VetoSwitch<T>` | **done** | Bound to `bool` for on/off, or to `bool?` with `ThreeState` for off/on/indeterminate. Two-state is an ARIA `switch`; three-state is an ARIA `checkbox`, the only role whose `aria-checked` may be `mixed`. Cycle order, colour, size, variant, label placement, state text and thumb icons are all parameters. 15 Playwright specs. |
| `VetoCheckBox` | **done** | In Veto.CheckBox. `bool` for checked/unchecked, `bool?` with `ThreeState` for indeterminate (null) - the select-all state. Shares `VetoSwitch`'s state machine rather than restating it: both now derive from `VetoToggleBase<TValue>` (in Veto.Switch), which owns the states, `Order`, state texts, `BeforeChange` veto, `Loading` and the InputBase change pipeline; each control supplies only its markup, role and keys. Always an ARIA `checkbox` (`mixed` when indeterminate), Space toggles; `CheckedIcon`/`IndeterminateIcon`, `Color`, `Size`, `Variant`, `LabelPlacement`, validation, and `Bordered`/`BorderStyle`/`BorderColor`/`BorderWidth`/`Background` for the box at rest. 10 Playwright specs. |
| `VetoRadioGroup` | **done** | In Veto.RadioGroup. Generic over the value type (inferred for `VetoRadio` children through `CascadingTypeParameter`). Options as `VetoRadio` children - `Label`, or child content for markup of its own, and `Disabled` - or from `Items` with `ItemText`/`ItemDisabled`, or both. Native radio inputs sharing one `name`, so the browser gives one Tab stop, arrow keys that select and skip disabled options; restyled with `appearance: none`. ARIA `radiogroup` named by its `Label`; `Orientation` column or wrapping row; `Color`, `Size`, `Variant`; read-only keeps the options focusable; `Bordered`/`BorderStyle`/`BorderColor`/`BorderWidth`/`Background` for every circle. `Multiple` turns the options into check boxes in an ARIA `group`, bound through `@bind-Values` (`IReadOnlyList<TValue>`, pick order; validation follows the list) with `MaxSelected`. 10 Playwright specs. |
| `VetoSelect<T>` | **done** | In Veto.Select. WAI-ARIA combobox: select-only by default (Arrow Down/Enter/Space open; arrows, Home/End, Page Up/Down move the highlight and skip disabled options; type-ahead; Enter/Space pick; Escape/Tab close), or `Searchable` - a search box that filters (`Filter` to override "contains") and highlights the first match. Focus never leaves the field; the highlight is `aria-activedescendant`, scrolled into view by a small JS module. `Items` + `ItemText`/`ItemDisabled`, `ItemTemplate` for the list and `ValueTemplate` for the field, `Clearable`, `NoResultsText`, `MaxListHeight`, `Color`, `Size`, `Variant`, validation. The logic lives in `VetoSelectBase<TItem, TValue>` with a shared field and list, so `VetoMultiSelect` reuses all of it. The list is a `popover="manual"` in the top layer, kept under the field by JS, so clipping and stacking-context ancestors cannot hide it; no edge flip until `VetoPopover`. `VetoKeyedSelect<TItem, TKey>` shares its field and list (`VetoSingleSelectBase`) and binds an option's key via `ItemKey`; both take `ValueText` for the field's own text. 15 Playwright specs. Not yet: option groups, `VetoSelectItem` children. |
| `VetoMultiSelect<T>` | **done** | In Veto.Select, on `VetoSelectBase` with Select's field and list, so the keyboard model is the same - except Enter/Space toggle and the list stays open. Bound to `IReadOnlyList<TItem>` in pick order. Removable chips (`ChipTemplate`, `MaxChips` collapsing the rest to "+N"), `ShowSelectAll` (tri-state, acts on the options in view; Ctrl+A from the keyboard), Backspace removes the last chip, `MaxSelected` disables the rest once reached, `Searchable` with the search box after the chips, `Clearable`, validation. 7 Playwright specs. |
| `VetoDatePicker` / `VetoTimePicker` | planned | `Components/DateTime/` is an empty folder waiting for these. |
| `VetoNumberInput` | **done** | In Veto.NumberInput. Any numeric type, or its nullable form (empty is null). `Min`/`Max`/`Step`, `LargeStep` (default ten steps) on Page Up/Down and Shift+arrows, `Clamp` (default on; off rejects out-of-range values with a validation message), `SnapToStep`, `Format` and `Culture`, `Prefix`/`Suffix` (accepted if typed). `Steppers` = Split, Stacked or None; the buttons disable at the ends and are not tab stops. An ARIA `spinbutton` on a text input - no wheel changes or browser spinners - bound with `@bind:get/:set` so a clamp onto the current value still rewrites the box. `Bordered`, `BorderStyle`, `BorderColor`, `BorderWidth` (steppers too) and `Background`, as on the text box. 8 Playwright specs. Not yet: press-and-hold repeat on the steppers. |
| `VetoSlider<T>` | **done** | Generic over the number type. `Min`/`Max`/`Step`, marks - generated or supplied, labelled with a number or a word - `SnapToMarks`, and `Range` for a second thumb bound through `@bind-UpperValue`. Built on native range inputs, so keyboard, touch and pointer capture come from the browser; only the rail, the fill and the marks are drawn. 16 Playwright specs. |
| `VetoRating<T>` | **done** | A score out of `Max` icons, six by default, from any icon. `AllowHalf` clips a filled copy over an empty one, so halves work for every icon rather than the few with a purpose-drawn half glyph. One tab stop reporting as an ARIA slider, named scores through `ItemLabels`. 17 Playwright specs. |
| `VetoFileUpload` | idea | Drag-and-drop, previews, progress. |
| `VetoColorPicker` | idea | Would pair well with the theming work. |
| `VetoMagicTextBox` | done | Collapses to `CollapsedLines` and offers a toggle only when the text genuinely overflows, measured in the browser. Corner slots for the consumer's own buttons, plus a copy button revealed on hover or pinned with `CopyReveal`. Note this supersedes the `docs/Concept.md` reading of the name - *"text splitter splits the text into separate portions in input field"*, a tag / token input - which is still unbuilt and would need a name of its own. |
| `VetoCron` | **done** | Visual cron-expression builder. Seven shapes (every-n minutes through yearly, plus raw), the expression always visible and editable underneath, read back as a sentence, with the next runs worked out. Parser, describer and scheduler are plain classes usable without the component (`VetoCronExpression`, `VetoCronDescriber`, `VetoCronSchedule`), covered by 44 unit tests. Warns about cron's "either day" rule, which is almost never what the author meant. **The describer is built in and English only on purpose** - `Describer` is the seam for `CronExpressionDescriptor` and its ~25 languages, so the library keeps its zero dependencies and the docs site carries the package instead. `Bordered="false"` drops every border - the builder's box and each control's - keeping the focus ring. 23 Playwright specs, plus 44 unit tests. |

## 6. Data display

| Component | Status | Notes |
|---|---|---|
| `VetoTable<TItem>` | **done** | header/row/footer templates on the component contract, null-safe `Items`, empty state, caption, striped/bordered/hover/dense, sticky header, clickable rows, `RowClass`, `ItemKey`. **Paging**: `Paging` = `Pages` (Previous/Next, bindable `PageIndex`) or `Scroll` (infinite feed: an `IntersectionObserver` sentinel plus a Load more button), over `Items` or `AsyncItems` - an `IAsyncEnumerable<TItem>` read only as far as the page or scroll needs, cancelled and disposed when replaced. **Virtualization**: `ItemsProvider` (Blazor's `Virtualize` contract, only the rows in view fetched and rendered) or `Paging="Virtualize"` over `Items`, with `RowHeight`, `OverscanCount`, an `ItemComparer` built from `ItemKey`, and `RefreshAsync()`. A new page or stream scrolls the table's own box back to its first row. The item sources - `Items`, `AsyncItems`, `ItemsProvider`, one at a time - live on `VetoDataComponentBase<TItem>` in Veto.Core for other data components to reuse. **Sorting**: `VetoTableSortHeader` cells in HeaderTemplate (`aria-sort`, ascending → descending → off); the table sorts Items by `By`, and reports a bindable `Sort` for AsyncItems/ItemsProvider sources to sort. **Pager**: first/previous/page numbers/next/last, go-to-page box, rows-per-page picker (`PageSizeOptions`, default 5/10/25/50/100), range line, and a fixed-width page window - seven slots once there are more than seven pages, each sized for the highest page number - so Previous and Next stay under the pointer while paging; it sits below an inner scroll box so it never covers rows. **Selection**: `Selection` = `Single` (a radio per row) or `Multiple` (a checkbox per row and a select-all for the rows in view), bindable `SelectedItems`, kept across pages and reloads by `ItemKey`. |
| `VetoList<TItem>` | idea | Simpler than a table; rows with leading/trailing slots. |
| `VetoTree<TItem>` | idea | Expand/collapse, lazy children, keyboard navigation. |
| `VetoGantt` | **done** | Project/task tree, day/week/month zoom, text and category filters, today marker and navigation, milestones, per-row colours, CSV + JSON export with an `OnExport` hook, and dependency arrows between chained rows. |
| `VetoGantt` drag to reschedule | **done** | Drag a bar to move it and its edges to resize, or do both from the keyboard. `Editable` and `Resizable` are off by default. Each reader's edits are kept in their own browser through PGlite, mirrored to `localStorage` so a slow CDN cannot lose them, with a reset control and optional alphabetical ordering. |
| `VetoGauge` | **done** | A dial for one number: filled arc or swinging needle, `Bands` for a tachometer's red line, and `FollowBands` so the reading colours itself. Drawn as plain SVG - the arc is revealed with a dash offset rather than by swapping the path, because `d` cannot be transitioned. Ticks and their numbers are drawn *inside* the arc: outside put them at radius 106 in a viewBox whose radius is 100, so they were clipped. Needle length, width and colour, the hub, the tick-number size and the printed reading's size are all parameters - a long unit like `km/h` needs a smaller reading or it runs out over the scale. `Background` and `FaceContent` print a dial face - a gradient, an image, a maker's plate - under the ticks, so the needle sweeps over it. `FlickerFrom` makes the dial flicker like a neon tube past a threshold, held steady under reduced motion. `TransitionDuration` matters: the default ease is right for a polled dial and wrong for a driven one, where every new value restarts it and the needle trails its input. Live values come from `ValueProvider` (any function) or `PollUrl` + `PollJsonPath` (the app's `HttpClient`), neither polling until `PollInterval` is set. The docs site drives a pair of them from a seven-speed gearbox model. 40 Playwright specs. |
| `VetoChart` | idea | `Components/Charts/` is empty. Big surface - probably wrap an existing JS chart library rather than draw from scratch. |
| `VetoBadge` / `VetoChip` | planned | Small, high-use, cheap. |
| `VetoAvatar` | idea | Image, initials fallback, groups. |
| `VetoTerminalBox` | done | Window chrome plus `VetoTerminalLine` children (or a `Command` shorthand), a per-character typing animation that reveals text already in the DOM, and a copy button that collects the commands and skips prompts and output. Terminal colours are their own tokens in `VetoStyles.css` - a terminal stays dark in both themes. |
| `VetoPara` | stub | `Components/Para/` is empty. A typography component - decide if it earns its place over plain `<p>` plus tokens. |
| `VetoKbd` + `VetoShortcut` / `VetoShortcutList` | **done** | Key caps for documentation, tooltips and menu hints. A combination is one string - `Keys="Ctrl+Shift+P"` - split into a `<kbd>` per key nested inside an outer one, which is what the HTML spec prescribes for a chord. `Symbols` swaps in ⌘/⇧/⌥ but stays off by default because a screen reader reads a glyph badly. The shortcut list is a real `<dl>`; descriptions left, keys aligned down the right, which is what makes a reference list scannable. `Bordered="false"` drops the cap and leaves the key as tinted text. 16 Playwright specs. |
| `VetoHandbookPage` / `VetoHandbookToc` | **done** | A documentation article and its contents rail, built from one section list so they cannot disagree. Anchor links are path-qualified, which is what makes them work under a `<base href>`. Optional landing highlight. |
| `VetoCode` | **done** | Monospaced, scrollable, copy button. Renders code as text so Razor snippets display rather than execute. |

## 7. Feedback and overlay

| Component | Status | Notes |
|---|---|---|
| `VetoToast` + `IVetoToastService` | **done** | **Notifications.** Inject the service anywhere and call it; one `VetoToastHost` in the layout renders everything. Six positions, eleven animations (a toast always leaves the way it came in), stacking with `MaxToasts`, `Sticky` toasts that never hide, and `Duplicates` Allow/Block/Replace - Replace folds a repeat into the toast on screen and counts it. The service owns the list, the host owns the clock: a caller's `Duration` may be null and only the host knows what null means. The countdown is a CSS animation, not a render per frame. 15 Playwright specs. |
| `VetoToolTip` | planned | `Components/ToolTip/` is empty, and `docs/Concept.md` opens with *"hover over an element to trigger something"* - this is that. Hover/focus triggered, collision-aware placement. |
| `VetoDialog` / `VetoModal` | planned | Focus trap, Escape to close, scroll lock, `async` result. |
| `VetoDrawer` | idea | Slide-in panel from any edge; shares mechanics with dialog and dock. |
| `VetoPopover` | planned | The positioning engine `VetoToolTip`, `VetoSelect` and `VetoDialog` would share, and which `VetoMenu` would then adopt. `VetoMenu` ships without it on purpose - CSS placement covers the common cases - so what is left for the engine is exactly the two things CSS cannot do: flipping away from the edge of the viewport, and escaping a clipping ancestor. Worth building once, deliberately. |
| `VetoAlert` | planned | Inline severity banner. |
| `VetoProgress` | **done** | Linear or circular (`Shape`), determinate and indeterminate, with proper `progressbar` semantics. The ring grows by offsetting a dash rather than redrawing the path - `d` cannot be transitioned - and its radius pulls in by half the stroke width or the stroke clips at the edge of the viewBox. `Segments` notches the bar into game-style pips, drawn *over* one fill so a part-filled pip still reads as part-filled. `Trail` is the damage bar: hold the old value and the gap between the two is the hit. `Runner` carries content along the leading edge (a car, a jet) on its own rail outside the track, which clips. `ValueContent` prints the number in its own units - bytes, files, time left - and is handed the component so it can read `Value`, `Max` and `Percent`. |
| `VetoSkeleton` | **done** | Text, rectangle and circle placeholders; multi-line blocks end short. Hidden from assistive technology. |
| `VetoBlinkText` | **done** | Teletype reveal with a blinking cursor, punctuation pauses, word mode, optional glyph scramble, and an `IAsyncEnumerable` stream input for API or model output. |
| `VetoSpinner` | **done** | Indeterminate wait; decorative unless given a label. |
| `VetoLoadingOverlay` | **done** | Veils content being refreshed and marks it inert. |
| `VetoConfirm` | idea | Convenience wrapper over dialog: `await Confirm.AskAsync(...)`. |

## 8. Utility

| Component | Status | Notes |
|---|---|---|
| `VetoIcon` + `VetoIcons` | **done** | SVG path constants, 128 built in, arbitrary SVG accepted. No font, no dependency. Grouped into UI glyphs, file formats (CSV, JSON, PDF, spreadsheet, archive, image, code), and simplified brand marks (Google, GitHub, Instagram, Facebook, TikTok, X, LinkedIn, YouTube, Discord, WhatsApp, Telegram, Slack, Reddit, Twitch, Apple, Microsoft) drawn in the same 24x24 stroke style as the rest. The brand marks are other companies' trademarks - Veto draws them; whether a given app may use one is that app's question. |
| `VetoIconButton` | **done** | Icon-only button; renders an anchor when `Href` is set. |
| `VetoButtonGroup` | **done** | Related buttons as one segmented control: touching borders collapse and only the outer corners round. `Size` is set once on the group and normalises every button in it, so a group cannot come out uneven. `Separators` draws a line between every child; `VetoButtonGroupSeparator` places one between only some. `VetoButtonGroupText` embeds a muted, non-interactive label. `IsToolbar` reports the outermost container as an ARIA toolbar - the rich-text-editor pattern. 12 Playwright specs. |
| `VetoButtonReveal` | **done** | One button that unfolds into several on hover - the compact form of a toolbar row. The revealed actions are ordinary `VetoIconButton` children, staggered in with a per-position delay. Reachable three ways, because hover alone would strand a keyboard and a touch screen: the pointer arriving, focus landing anywhere in the cluster, or a tap on the trigger. `Direction` = End / Start / Up / Down, with Start and Up reversing the visual order while leaving the trigger first in the DOM so Tab still reaches it first. Given `OnClick` the trigger becomes a real action and the cluster stays the pointer's shortcut to the variants. Closed, the actions are `inert` rather than `display: none`, so they hold their place and the reveal can be a transition. 23 Playwright specs. |
| `VetoPortal` | idea | Renders children at the document root - the primitive under dialog, toast and popover. |
| `VetoClickOutside` / `VetoFocusTrap` | idea | Behaviour helpers, not visual components. |
| `VetoVirtualize` | idea | Blazor already ships `Virtualize`; only wrap it if we add something. |

---

## Open questions

1. ~~**Icons**~~ - settled: `VetoIcon` takes an SVG path string, with `VetoIcons` shipping 128 constants and arbitrary SVG accepted. No font, no package dependency.
2. **Popover engine** - build one positioning primitive first, or let each overlay solve placement itself? Building it once is more work up front and much less later.
3. **Charts** - wrap a JS library, or leave charts out of scope entirely?
4. **The inherited stubs** - `TerminalBox` and `MagicTextBox` are interesting but unlike the rest of the set. Promote them to first-class components, or move them to a `Veto.Extras` package? (`3dDiv` became `VetoTilt3D`; `CronUI` became `VetoCron`; `DarkModeSwitch` was deleted for leaking global CSS.)
5. **`Para`** - does a typography component earn its place, or do tokens plus plain HTML cover it?
6. **PGlite's weight** - a full Postgres compiled to WebAssembly is several megabytes to store a handful of date overrides. It is opt-in and falls back to `localStorage`, but worth revisiting whether it earns its place for this particular job.

## Done

1. Theming engine - service, palette model, provider, toggle, anti-flash script
2. Foundation - the component contract, design tokens, `CssBuilder`/`StyleBuilder`
3. `VetoIcon` + `VetoIcons`, `VetoIconButton`, `VetoButton`, `VetoCode`
4. Layout components - `Stack`, `Grid`, `Container`, `Card`, `Divider`, `Spacer`
5. Shell - `VetoLayout`, `VetoAppBar`, `VetoDrawer` (all four variants), `VetoMainContent`, `VetoFooter`, `VetoNavMenu`
6. Layout presets - `VetoDocsLayout`, `VetoDockLayout`, `VetoDashboardLayout`, plus the gallery and live demos
7. `VetoDock` - both appearances, all four edges, auto-hide, keyboard traversal
8. `VetoTilt3D` - rewritten from the unusable `3dDiv`
9. `VetoHandbookPage` + `VetoHandbookToc`
10. `VetoGantt` - tree, zoom, filters, navigation, export, dependency arrows, drag to reschedule with per-user persistence
11. Loading - `VetoSpinner`, `VetoProgress`, `VetoSkeleton`, `VetoLoadingOverlay`
12. `VetoBlinkText` - teletype reveal with streaming input
13. `Glow` and `Ping` on every component, and `VetoLink` with the underline reveal

## In progress

Nothing. `VetoGantt` editing and persistence landed - see below.

## Recently done

**`VetoGantt` editing and persistence** - 11 specs in `VetoGanttEditingTests`, all green.

- [x] Drag a bar to move it, snapped to the current zoom unit
- [x] Drag its edges to resize
- [x] Keyboard equivalents, so it works without a mouse
- [x] `OnItemChanged`, so an app can store changes server-side instead
- [x] Per-user persistence in the browser through PGlite, falling back to `localStorage` when it cannot load
- [x] A reset control, so someone can clear what was cached about them
- [x] Optional alphabetical ordering, off by default so source order is respected

Two things worth remembering from building it:

- Dragging is one delegated pointer handler on the grid, not a handler per bar. Bars come and
  go as rows are filtered, collapsed and re-sorted, and per-bar handlers would have to be
  attached and detached in step with every render.
- PGlite is fetched over the network, so whether it is available varies from one visit to the
  next. `veto-gantt-store.js` therefore keeps a `localStorage` mirror alongside it and routes
  every read and write through one opening promise; without that, edits saved on a visit where
  PGlite loaded were read back on a visit where it did not, and looked lost.

## Next

2. Overlays: the popover engine, then `ToolTip`, `Menu`, `Dialog`
3. Remaining form inputs - `TextArea`, `CheckBox`, `RadioGroup`, `Select`, date and time pickers
4. ~~`VetoTable` promoted to a real component~~ - done
5. ~~Circular variant of `VetoProgress`~~ - done
6. Retire the legacy fixture pages under `VetoWeb.Client/Pages/Components`, migrating their specs to the `/docs` routes