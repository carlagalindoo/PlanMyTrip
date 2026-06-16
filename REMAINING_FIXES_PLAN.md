# Modal-Based Edit Pattern Pages (ALL AFFECTED BY SAME BUG)

Based on file listing, pages with "Total" + item type likely have edit modals:
1. TotalFlight.cshtml ✅ FIXED
2. TotalExpense.cshtml ⏳ NEEDS FIX
3. TotalDestination.cshtml ⏳ NEEDS FIX
4. TotalActivity.cshtml - NOT IN FILE LIST (might not exist or Activity might use different pattern)

Let me verify by checking if there's a TotalActivity page...
If it exists: Apply same fixes
If not: Activity edits might be in TripSummary or handled differently

## Key Files for Expense Fix

- PlanMyTrip\Pages\TotalExpense.cshtml - Modal JavaScript
- PlanMyTrip\Pages\TotalExpense.cshtml.cs - OnPostEdit() validation

## Key Files for Destination Fix

- PlanMyTrip\Pages\TotalDestination.cshtml - Modal JavaScript
- PlanMyTrip\Pages\TotalDestination.cshtml.cs - OnPostEdit() validation

## Strategy

Apply the exact fix pattern from Flight to both Expense and Destination:
1. Replace modal JavaScript getElementById with querySelector
2. Add trip validation in OnPostEdit()
3. Add TempData error/success messages
4. Update Razor to display messages
