# Comprehensive Fix Guide for Remaining Modal Pages

## CRITICAL ISSUE SUMMARY
Modal JavaScript in TotalExpense and TotalDestination uses `getElementById()` instead of `querySelector('input[name="..."]')`, causing the EditTripId to not be properly bound to the form, resulting in FK constraint violations.

## FILE MODIFICATION REQUIREMENTS

### 1. TotalExpense.cshtml.cs - Replace OnPostEdit() Method

Find this method:
```csharp
public IActionResult OnPostEdit()
```

Replace the ENTIRE method body with:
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

---

### 2. TotalExpense.cshtml - Update Modal JavaScript

In the TotalExpense.cshtml file, find the line that says:
```javascript
document.getElementById('EditId').value = id;
```

Replace the ENTIRE openEditModal function. Find this section:
```javascript
function openEditModal(id, description, amount, tripId) {
	document.getElementById('EditId').value = id;
	document.getElementById('EditDescription').value = description;
	document.getElementById('EditAmount').value = amount;
	document.getElementById('EditTripId').value = tripId;
	new bootstrap.Modal(document.getElementById('editModal')).show();
}
```

Replace it with:
```javascript
function openEditModal(id, description, amount, tripId) {
	// Set the actual form fields (by name, which is what ASP.NET uses for binding)
	document.querySelector('input[name="EditId"]').value = id;
	document.querySelector('input[name="EditTripId"]').value = tripId;
	document.querySelector('input[name="EditDescription"]').value = description;
	document.querySelector('input[name="EditAmount"]').value = amount;

	// Also update display fields so user can see what they're editing
	document.getElementById('displayDescription').value = description;
	document.getElementById('displayAmount').value = amount;

	// Sync display changes back to hidden form fields before submit
	document.getElementById('displayDescription').addEventListener('change', function() {
		document.querySelector('input[name="EditDescription"]').value = this.value;
	});
	document.getElementById('displayAmount').addEventListener('change', function() {
		document.querySelector('input[name="EditAmount"]').value = this.value;
	});

	console.log('Modal opened with tripId:', tripId, 'Form field value:', document.querySelector('input[name="EditTripId"]').value);
	new bootstrap.Modal(document.getElementById('editModal')).show();
}
```

---

### 3. TotalExpense.cshtml - Update Form Fields

In the edit modal form, find this section:
```html
<input asp-for="EditDescription" class="form-control" />
```

And change it to:
```html
<input id="displayDescription" type="text" class="form-control" />
```

And find:
```html
<input asp-for="EditAmount" type="number" step="0.01" class="form-control" />
```

Change to:
```html
<input id="displayAmount" type="number" step="0.01" class="form-control" />
```

IMPORTANT: Add these hidden inputs at the top of the modal body:
```html
<input type="hidden" asp-for="EditDescription" />
<input type="hidden" asp-for="EditAmount" />
```

---

### 4. TotalExpense.cshtml - Add Error/Success Messages

At the very top of the file, right after `<div class="container mt-4">`, add:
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

---

## REPEAT THE SAME PROCESS FOR DESTINATION

### TotalDestination.cshtml.cs - Replace OnPostEdit()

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
		TempData["ErrorMessage"] = "You do not have permission to modify this destination.";
		return RedirectToPage();
	}

	var destination = new Destination(EditId, EditTripId, EditCountry, EditCity, EditDescription);

	try
	{
		_destinationRepository.Update(destination);
		TempData["SuccessMessage"] = "Destination updated successfully.";
	}
	catch (Exception ex)
	{
		TempData["ErrorMessage"] = $"Error updating destination: {ex.Message}";
		System.Diagnostics.Debug.WriteLine($"Update error: {ex}");
	}

	return RedirectToPage();
}
```

### TotalDestination.cshtml - Update openEditModal

Find and replace the openEditModal function with:
```javascript
function openEditModal(id, country, city, description, tripId) {
	// Set the actual form fields (by name, which is what ASP.NET uses for binding)
	document.querySelector('input[name="EditId"]').value = id;
	document.querySelector('input[name="EditTripId"]').value = tripId;
	document.querySelector('input[name="EditCountry"]').value = country;
	document.querySelector('input[name="EditCity"]').value = city;
	document.querySelector('input[name="EditDescription"]').value = description;

	// Also update display fields so user can see what they're editing
	document.getElementById('displayCountry').value = country;
	document.getElementById('displayCity').value = city;
	document.getElementById('displayDescription').value = description;

	// Sync display changes back to hidden form fields before submit
	document.getElementById('displayCountry').addEventListener('change', function() {
		document.querySelector('input[name="EditCountry"]').value = this.value;
	});
	document.getElementById('displayCity').addEventListener('change', function() {
		document.querySelector('input[name="EditCity"]').value = this.value;
	});
	document.getElementById('displayDescription').addEventListener('change', function() {
		document.querySelector('input[name="EditDescription"]').value = this.value;
	});

	console.log('Modal opened with tripId:', tripId, 'Form field value:', document.querySelector('input[name="EditTripId"]').value);
	new bootstrap.Modal(document.getElementById('editModal')).show();
}
```

### TotalDestination.cshtml - Update Form Fields

Change display inputs from `asp-for` to IDs:
- `asp-for="EditCountry"` → `id="displayCountry"`
- `asp-for="EditCity"` → `id="displayCity"`
- `asp-for="EditDescription"` → `id="displayDescription"`

Add hidden fields:
```html
<input type="hidden" asp-for="EditCountry" />
<input type="hidden" asp-for="EditCity" />
<input type="hidden" asp-for="EditDescription" />
```

### TotalDestination.cshtml - Add Error/Success Messages

Same as Expense - add at top after `<div class="container mt-4">`:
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

---

## TESTING

After applying all changes:
1. Rebuild the solution
2. Test Expense update - should now save without "trip doesn't exist" error
3. Test Destination update - should now save without "trip doesn't exist" error
4. Verify success/error messages appear properly
5. Check browser console for any JavaScript errors
