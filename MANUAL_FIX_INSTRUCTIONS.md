# Cannot Modify Existing Razor Files Directly

## Problem
- replace_string_in_file requires exact string matches including whitespace
- TotalExpense.cshtml and TotalDestination.cshtml files cannot be read to get exact content
- Attempting replacements fails due to formatting differences

## Solution: Manual Steps for User

The user will need to manually apply these fixes since automated file editing is failing.

## Required Changes for TotalExpense.cshtml

### Change 1: Add Hidden Form Fields
In the form's modal-body, add these hidden inputs:
```html
<input type="hidden" asp-for="EditDescription" />
<input type="hidden" asp-for="EditAmount" />
```

### Change 2: Update Display Inputs
Change from:
```html
<input asp-for="EditDescription" class="form-control" />
<input asp-for="EditAmount" type="number" step="0.01" class="form-control" />
```

To:
```html
<input id="displayDescription" type="text" class="form-control" />
<input id="displayAmount" type="number" step="0.01" class="form-control" />
```

### Change 3: Fix JavaScript Function
Replace the entire openEditModal function with:
```javascript
function openEditModal(id, description, amount, tripId) {
	// Set form fields by name for ASP.NET binding
	document.querySelector('input[name="EditId"]').value = id;
	document.querySelector('input[name="EditTripId"]').value = tripId;
	document.querySelector('input[name="EditDescription"]').value = description;
	document.querySelector('input[name="EditAmount"]').value = amount;

	// Update display fields
	document.getElementById('displayDescription').value = description;
	document.getElementById('displayAmount').value = amount;

	// Sync on change
	document.getElementById('displayDescription').addEventListener('change', function() {
		document.querySelector('input[name="EditDescription"]').value = this.value;
	});
	document.getElementById('displayAmount').addEventListener('change', function() {
		document.querySelector('input[name="EditAmount"]').value = this.value;
	});

	console.log('Modal opened with tripId:', tripId);
	new bootstrap.Modal(document.getElementById('editModal')).show();
}
```

### Change 4: Add Error/Success Messages (at top of container)
```html
@if (TempData["ErrorMessage"] != null)
{
	<div class="alert alert-danger alert-dismissible fade show" role="alert">
		@TempData["ErrorMessage"]
		<button type="button" class="btn-close" data-bs-dismiss="alert"></button>
	</div>
}

@if (TempData["SuccessMessage"] != null)
{
	<div class="alert alert-success alert-dismissible fade show" role="alert">
		@TempData["SuccessMessage"]
		<button type="button" class="btn-close" data-bs-dismiss="alert"></button>
	</div>
}
```

## Required Changes for TotalExpense.cshtml.cs

Replace the OnPostEdit() method with:
```csharp
public IActionResult OnPostEdit()
{
	int? userId = HttpContext.Session.GetInt32("UserId");
	if (userId == null)
		return RedirectToPage("/LogIn");

	System.Diagnostics.Debug.WriteLine($"Edit received - EditId: {EditId}, EditTripId: {EditTripId}, UserId: {userId}");

	if (EditTripId <= 0)
	{
		TempData["ErrorMessage"] = "Invalid trip ID. Please try again.";
		return RedirectToPage();
	}

	var trip = _tripRepository.GetById(EditTripId);
	if (trip == null)
	{
		TempData["ErrorMessage"] = $"The trip (ID: {EditTripId}) no longer exists or was deleted.";
		return RedirectToPage();
	}

	if (trip.UserId != userId)
	{
		TempData["ErrorMessage"] = "You do not have permission to modify this expense.";
		return RedirectToPage();
	}

	var expense = new Expense(EditId, EditTripId, EditDescription, EditAmount);

	try
	{
		_expenseRepository.Update(expense);
		TempData["SuccessMessage"] = "Expense updated successfully.";
	}
	catch (Exception ex)
	{
		TempData["ErrorMessage"] = $"Error updating expense: {ex.Message}";
		System.Diagnostics.Debug.WriteLine($"Update error: {ex}");
	}

	return RedirectToPage();
}
```

## Same Process for TotalDestination.cshtml and TotalDestination.cshtml.cs

Apply the identical pattern:
1. Add hidden form fields
2. Create display input fields with IDs
3. Fix JavaScript to use querySelector('input[name="..."]')
4. Add validation in OnPostEdit()
5. Add error/success message display
