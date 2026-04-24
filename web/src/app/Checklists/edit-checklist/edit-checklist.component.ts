import { Component, Inject, OnInit } from '@angular/core';
import {
  FormArray,
  FormBuilder,
  FormGroup,
  Validators,
  AbstractControl,
  ValidationErrors,
  ValidatorFn,
} from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialog } from '@angular/material/dialog';
import { Router } from '@angular/router';
import { AlertsService } from 'src/app/services/alerts.service';
import { ChecklistService } from 'src/app/services/checklist.service';
import { ProjectService } from 'src/app/services/project.service';
import { UserService } from 'src/app/services/user.service';

@Component({
  selector: 'app-edit-checklist',
  templateUrl: './edit-checklist.component.html',
  styleUrls: ['./edit-checklist.component.css'],
})
export class EditchecklistComponent implements OnInit {
  editChecklistForm!: FormGroup;
  submitted = false;
  isLoading = false;

  email: any;
  loginUserId: any;
  userRole: any;

  checklistId: any;
  existingData: any;

  projectList: any[] = [];
  predefinedOptions: string[] = [];

  constructor(
    private fb: FormBuilder,
    private router: Router,
    private dialog: MatDialog,
    private userService: UserService,
    private projectService: ProjectService,
    private checklistService: ChecklistService,
    private alert: AlertsService,
    @Inject(MAT_DIALOG_DATA) public data: any,
  ) {
    this.checklistId = data?.checklistId;
    this.existingData = data?.checklistData;
  }

  ngOnInit(): void {
    this.editChecklistForm = this.fb.group({
      checklistName: ['', [Validators.required, this.noWhitespaceValidator()]],
      checklistDescription: [''],
      projectId: [null, Validators.required],
      items: this.fb.array([]),
    });

    const userdetails = JSON.parse(
      localStorage.getItem('User_data_obj') || '{}',
    );
    this.email = userdetails.Email;

    this.userService.GetUserByEmail(this.email).subscribe((res) => {
      this.loginUserId = res[0].userId;
      this.userRole = res[0].userRole;
      this.projectService
        .GetProjectsByUser(this.loginUserId)
        .subscribe((projects) => {
          this.projectList = projects;
          this.populateForm();
        });
    });
  }

  populateForm(): void {
    if (!this.existingData) return;

    this.editChecklistForm.patchValue({
      checklistName: this.existingData.checklistName,
      checklistDescription: this.existingData.checklistDescription,
      projectId: this.existingData.projectId,
      status: this.existingData.status || 'Active',
    });

    const existingItems: any[] = this.existingData.items || [];

    if (existingItems.length === 0) {
    } else {
      existingItems.forEach((item) => {
        this.items.push(
          this.fb.group({
            checklistItemId: [item.checklistItemId || null],
          }),
        );
      });
    }
  }

  noWhitespaceValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const isWhitespace = (control.value || '').trim().length === 0;
      return isWhitespace ? { whitespace: true } : null;
    };
  }

  get f() {
    return this.editChecklistForm.controls;
  }

  get items(): FormArray {
    return this.editChecklistForm.get('items') as FormArray;
  }

  createItem(): FormGroup {
    return this.fb.group({
      checklistItemId: [null],
    });
  }

  submit(): void {
    this.submitted = true;
    if (this.editChecklistForm.invalid) return;
    this.updateChecklist();
  }

  updateChecklist(): void {
    this.isLoading = true;
    const formVal = this.editChecklistForm.value;

    const payload = {
      checklistId: this.checklistId,
      checklistName: formVal.checklistName.trim(),
      projectId: formVal.projectId,
      userId: this.loginUserId,
      items: formVal.items.map((item: any, i: number) => ({
        checklistItemId: item.checklistItemId || null,
      })),
    };

    this.checklistService.updateChecklist(payload).subscribe({
      next: async (res) => {
        this.isLoading = false;
        this.dialog.closeAll();
        this.alert.successAlert(
          res.message || 'Checklist updated successfully',
        );
      },
      error: (err) => {
        this.isLoading = false;
        this.alert.errorAlertWrongCall();
        if (err.status === 409) {
          this.alert.warningAlert(
            err.error?.message || 'Checklist with this name already exists',
          );
        } else {
          this.alert.errorAlertWrongCall();
        }
      },
    });
  }
}
