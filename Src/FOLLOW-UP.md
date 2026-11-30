# Follow-up work

Review Rent Residentials and Rent Commercials together unless a task identifies a different scope. Priorities are not a suggested work order; confirm behavior and choose fixes before implementation. Paths below identify likely starting points, not an exhaustive list of files to edit.

## 1. Higher-severity risks: lost or inconsistent data

### Ownership consistency

**Files:** Rent Residential and Commercial property and listing view models.

Unsaved ownership changes immediately reach open listing editors, which can save before the property is saved. This is a design choice; discarding the property change does not undo a completed listing save.

### Persistence

**Files:** `Infrastructure\DataAccess\DataAccessService.cs`; Rent Residential and Commercial repositories and search-result handling; property and listing view models.

- [x] Listing deletion does not remove lessor and broker associations because the shared association tables do not reference listing rows. Review direct and property-editor deletion in both implementations; property-level contact searches can match remaining associations.
- [X] Both property upserts mark individual pictures and PDFs saved and unmodified before transaction commit. If a later statement or commit fails, rollback does not restore those flags. Review callers and retries; defer state changes until successful commit where appropriate.
- [X] Both listing upserts resolve an ID conflict without verifying that the existing row belongs to the supplied property. An ID collision or inconsistent caller data can update another property's listing while child and association writes use the supplied property ID. Review identity and ownership checks, including property-editor handoffs.

### Search

- [x] Both workflows update existing listing search results after a saved property rename and remove affected results after successful property or listing deletion, including property-editor listing deletion. Opening or duplicating a missing listing removes matching stale results and shows a warning; database errors preserve results and show error feedback. Existing result sets are synchronized in place; rerun the search to reapply filters or discover new matches.

### Numeric input and search

**Files:** Rent Residential and Commercial listing view models, search criteria and search pages; `Infrastructure\DataAccess\DataAccessService.cs`.

- [x] Both listing editors normalize Unicode and validate numeric input using the current culture. Contract values other than the searchable yen amounts retain their existing decimal representation. The fresh database stores searchable values as exact integers; no migration is provided.
- [x] Both workflows store unspecified listing floor area and commissions as NULL. Numeric floor-area and commission bounds exclude unspecified values while explicit zero remains searchable; unfiltered searches still include unspecified listings.
- [x] Management fees are yen-only in both workflows. Residential's invalid month/yen selector, unit model and fresh-schema column are removed; no migration is provided. Management-fee maxima exclude unspecified amounts and include explicit zero. All four commission maxima in both searches require a valid percent or yen unit, report missing/invalid units as input errors, and compare only the selected unit. A unit without a maximum does not filter results. Automated regressions cover mixed units, zero, unspecified amounts and boundaries; verify the fixed yen label and search feedback interactively.

## 2. Usability

### Validation, display, and feedback

**Files:** Rent Residential and Commercial property and listing view models; their basic, location, and media pages.

- [x] Both property editors reject a non-empty 不動産番号 shorter than 13 digits or 特定コード shorter than 4 characters before applying editor values, show field-specific feedback, and navigate to the basic page. Empty values remain allowed; input normalization and domain validation are preserved.
- [ ] Both listing editors now reconcile 特定コード textbox text with the accepted normalized value, report invalid input, and validate pasted replacements before truncation. Saving an incomplete non-empty code is blocked before applying values and navigates to the basic page. Automated input/save regressions pass; interactive verification remains: typing, IME/full-width and lowercase input, invalid and overlong paste, selection replacement, deletion/clearing, and save/reopen in both workflows.
- [x] Both property editors validate coordinates before applying editor values, show field-specific feedback, and navigate to the location page. Validation reuses the address setters' rules: blanks are allowed; invariant decimal syntax and latitude -90 to 90 / longitude -180 to 180 are preserved.

### Search usability

**Files:** Rent Residential and Commercial search criteria and pages.

- [x] Both search pages have no explicit way to clear selected handling type, transaction type, or commission unit. Selecting 未指定 for handling or transaction filters for listings stored with that value instead of removing the filter. Verify controls interactively and review reset behavior and labels.
- [x] Residential and Commercial keyword searches cover property name, listing name, full address, real-estate ID, station name, and applicable lessor name; placeholders state the scope.

## 3. Edge cases and exception handling

### Save, initialization, and input timing

**Files:** Rent Residential and Commercial property and listing view models, `Views\Listing\BasicPage.xaml`, and Residential `Views\FacilitiesPage.xaml`.

- [x] Property and listing editors catch and report population failures but can leave partially populated editors available for later changes and saves. Review initialization failure handling and protection against saving incomplete values in both implementations. In particular, report invalid saved typed-label keys and prevent saving a partially initialized editor that could overwrite the saved value.
- [x] Both property editors warn when location master data is unavailable or saved components or IDs do not match. Saving uses the displayed master selections and removes unmatched components; lookup errors do not interrupt population of other fields. Automated regressions cover matching, failures, parent changes, and database round trips; verify warnings and selection cascades interactively in both workflows.
- [x] Typed-label selections in Residential and Commercial property and listing editors compare keys and use their option-list instances; invalid assignments are reported. Automated regressions cover selection behavior; verify binding updates and navigation interactively.

### Search boundaries and dates

**Files:** Rent Residential and Commercial search criteria and pages; `Infrastructure\DataAccess\DataAccessService.cs`.

- [ ] Rent, management fee and yen commissions support whole yen from 0 to 1,000,000,000,000; floor area and percentage commissions support 0 to 1,000,000 with up to two decimal places. Both editors and searches reject out-of-range or over-precision values without rounding. Fresh-schema integer storage and inclusive integer comparisons give exact boundaries; no migration is provided. Verify the changed input controls and feedback interactively.
- [ ] Building-age search compares years without construction month, so results can exceed the requested age. Unknown dates use a 1900 sentinel that sufficiently large limits can match and that is ambiguous with an actual 1900 date. Review boundary and unknown-date semantics.

### The most unlikely and so-what edge cases

**Files:** Rent Residential and Commercial property and listing view models, media view models, editor windows, and relevant data-access code.

- [ ] Property and listing duplication continue after individual media copy failures and copy with overwrite enabled. If a PDF copies but its thumbnail fails, the PDF is omitted from the editor, and successful save clears tracking of the copied PDF, potentially leaving it unreferenced. Review partial copies, missing attachments, and destination collisions without automatically retrying deletion.
- [ ] After a failed property or listing PDF import, both implementations report the import failure but only log subsequent failures to delete partial PDFs or thumbnails. Review cleanup failure reporting without automatically retrying deletion.

**Files:** Rent Residential and Commercial property view models.

- [ ] Applying property values mutates the entity before validation and persistence complete, so discard after a failed save can send an unsaved ownership value instead of the last saved one. Review both property editors.

**Files:** Rent Residential and Commercial property and listing view models; contact-selection dialogs and person view models; `Presentation\Shell\ViewModels\MainViewModel.cs`.

- [ ] Contact selection can race with contact updates or deletion while loading, and confirmation can overlap updates that replace the displayed wrapper. Review property and listing editors, including messages arriving during save.

**Files:** `Presentation\Shell\ViewModels\MainViewModel.cs`, `Presentation\Shell\Views\MainWindow.xaml.cs`, Rent Residential and Commercial property and listing editor windows and view models, and search-result pages.

- [ ] Consider a shared busy flag to prevent overlapping opening, deletion, and saving operations across entry points.

**Files:** Rent Residential and Commercial `PropertyViewModel.cs` and `ListingViewModel.cs`; their listing editor windows and media view models; `Infrastructure\DataAccess\DataAccessService.cs`.

- [ ] Review shared mutable listing state between the property editor and open listing editors. Full-object copying and broader coordination are not planned at this stage.

## 4. Future work

### Accessibility

- [ ] Review accessible names and screen-reader behavior throughout the app, and add or correct labels where needed. Include the Residential listing commission fields and unit selectors, and the contract fee-unit selectors, using Commercial as a reference.

### DTO (Data Transfer Object)

- [ ] Consider creating shared DTOs for property and listing data (implement Clone()) to reduce shared mutable listing and property states. Review the current property and listing view models, including their media view models, and the data-access service.
