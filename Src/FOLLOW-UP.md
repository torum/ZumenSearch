# Follow-up work

Review the implementation scope identified for each task. Where multiple Rent domains share behavior, compare the relevant variants together. Priorities are not a suggested work order; confirm behavior and choose fixes before implementation. Paths below identify likely starting points, not an exhaustive list of files to edit.

## 1. Data consistency and editor state

### Ownership consistency

**Files:** Rent Residential and Commercial property and listing view models.

Unsaved ownership changes immediately reach open listing editors, which can save before the property is saved. This is a design choice; discarding the property change does not undo a completed listing save.

**Files:** Rent Residential and Commercial property view models.

- [ ] Applying property values mutates the entity before validation and persistence complete, so discard after a failed save can send an unsaved ownership value instead of the last saved one. Review both property editors.

**Files:** Rent Parking property and listing view models and editors.

- [ ] The Parking editor does not expose the unit-ownership choice. Its default is property-level ownership, while copied Residential navigation and PDF import rules restrict listing-level lessors, brokers and PDFs to unit-level ownership. Lessor searches also select the association level according to that flag. Review the Parking editor and confirm the intended ownership behavior.

### Shared editor state

**Files:** Rent Residential and Commercial `PropertyViewModel.cs` and `ListingViewModel.cs`; their listing editor windows and media view models; `Infrastructure\DataAccess\DataAccessService.cs`.

- [ ] Review shared mutable listing state between the property editor and open listing editors. Full-object copying and broader coordination are not planned at this stage.

## 2. Media failure handling

**Files:** Rent Residential and Commercial property and listing view models, media view models, editor windows, and relevant data-access code.

- [ ] Property and listing duplication continue after individual media copy failures and copy with overwrite enabled. If a PDF copies but its thumbnail fails, the PDF is omitted from the editor, and successful save clears tracking of the copied PDF, potentially leaving it unreferenced. Review partial copies, missing attachments, and destination collisions without automatically retrying deletion.
- [ ] After a failed property or listing PDF import, both implementations report the import failure but only log subsequent failures to delete partial PDFs or thumbnails. Review cleanup failure reporting without automatically retrying deletion.

**Files:** Rent Parking property and listing media view models and data-access code.

- [ ] Property picture and PDF updates and deletions identify attachments by GUID without checking the owning property. Since GUIDs provide limited accidental ID collision risk, this is primarily defensive context validation; review it if operations are exposed to mismatched caller context.

## 3. Concurrency and operation coordination

### Contact selection

**Files:** Rent Residential and Commercial property and listing view models; contact-selection dialogs and person view models; `Presentation\Shell\ViewModels\MainViewModel.cs`.

- [ ] Contact selection can race with contact updates or deletion while loading, and confirmation can overlap updates that replace the displayed wrapper. Review property and listing editors, including messages arriving during save.

### Overlapping operations

**Files:** `Presentation\Shell\ViewModels\MainViewModel.cs`, `Presentation\Shell\Views\MainWindow.xaml.cs`, Rent Residential and Commercial property and listing editor windows and view models, and search-result pages.

- [ ] Consider a shared busy flag to prevent overlapping opening, deletion, and saving operations across entry points.

**Files:** Rent Parking property view models and data-access code.

- [ ] Property deletion uses the GUID property ID without checking property context. The normal UI dispatches by context, so add defensive context validation for mismatched callers. A missing row is currently treated as success while the UI still attempts attachment cleanup; decide whether deletion should be idempotent or report a missing row as an error.

## 4. Accessibility

- [ ] Review accessible names and screen-reader behavior throughout the app, and add or correct labels where needed. Include the Residential listing commission fields and unit selectors, and the contract fee-unit selectors, using Commercial as a reference.

## 5. Future architecture

### Shared DTOs

- [ ] Consider creating shared DTOs for property and listing data (implement Clone()) to reduce shared mutable listing and property states. Review the current property and listing view models, including their media view models, and the data-access service.
