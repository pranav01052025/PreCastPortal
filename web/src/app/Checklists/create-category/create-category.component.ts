import { Component, Inject } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialog } from '@angular/material/dialog';
import { Router } from '@angular/router';
import { AlertsService } from 'src/app/services/alerts.service';
import { ChecklistService } from 'src/app/services/checklist.service';

@Component({
  selector: 'app-create-category',
  templateUrl: './create-category.component.html',
  styleUrls: ['./create-category.component.css']
})
export class CreateCategoryComponent {

  createCategoryForm!: FormGroup;
    submitted = false;

constructor(
    private fb: FormBuilder,
    private router: Router,
    private dialog: MatDialog,
    private checklistService: ChecklistService,
    private alert: AlertsService,
    @Inject(MAT_DIALOG_DATA) public data: any,
  ) {}


    ngOnInit(): void {
        this.createCategoryForm = this.fb.group({
          categoryName: ['', [Validators.required, this.noWhitespaceValidator()]],
        });
    
      }
    
      noWhitespaceValidator(): ValidatorFn {
        return (control: AbstractControl): ValidationErrors | null => {
          const isWhitespace = (control.value || '').trim().length === 0;
          return isWhitespace ? { whitespace: true } : null;
        };
      }

      get f() {
    return this.createCategoryForm.controls;
  }
       submit(): void {
    this.submitted = true;
    if (this.createCategoryForm.invalid) {
      return;
    }
    this.createCategory();
  }
  createCategory(): void {
  const formVal = this.createCategoryForm.value;

  const payload = {
     categoryName: formVal.categoryName.trim(),

  };

  this.checklistService.createCategory(payload).subscribe({
    next: async (res) => {

      this.dialog.closeAll();
      this.alert.successAlert(res.message || 'Category created successfully');
    },
    error: (err) => {
      if (err.status === 409) {
        this.alert.errorAlert(err.error?.message || 'Duplicate name found.');
      } else {
        this.alert.errorAlertWrongCall();
      }
    },
  });
}
}
