# Critical Issue: Modal Form Data Binding Failure

## Problem Summary
All edit modals (Flight, Expense, Destination, Activity) are failing to properly bind the TripId to form submissions.

## Root Cause
The JavaScript modal handler uses `getElementById()` to set form field values, but ASP.NET Razor binding uses the `name` attribute, not the `id` attribute.

### How ASP.NET Form Binding Works
```
Form submission POST → ASP.NET reads name="EditTripId" → Binds to property EditTripId
```

### How the Broken Code Works
```
JavaScript: document.getElementById('EditTripId').value = tripId;  // Sets ID-based element
ASP.NET Binding: Looking for name="EditTripId"  // Doesn't find it if only ID was set
Result: EditTripId receives default value (0 or null)
```

## The Fix
Use `document.querySelector('input[name="PropertyName"]')` instead of `document.getElementById()`

This ensures we're setting the actual form field that ASP.NET will read during POST.

## Impact
- Flight updates failing
- Expense updates failing  
- Destination updates failing
- Activity updates failing (likely)

All share the same modal + JavaScript pattern.

## Files to Fix
1. PlanMyTrip\Pages\TotalFlight.cshtml ✓ (DONE)
2. PlanMyTrip\Pages\TotalExpense.cshtml (TODO)
3. PlanMyTrip\Pages\TotalDestination.cshtml (TODO)
4. Any other "Total*.cshtml" files (TODO)
