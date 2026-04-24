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
  selector: 'app-create-checklist',
  templateUrl: './create-checklist.component.html',
  styleUrls: ['./create-checklist.component.css'],
})
export class CreateChecklistComponent implements OnInit {
  createChecklistForm!: FormGroup;
  submitted = false;

  email: any;
  loginUserId: any;
  userRole: any;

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
  ) {}

  ngOnInit(): void {
    this.createChecklistForm = this.fb.group({
      checklistName: ['', [Validators.required, this.noWhitespaceValidator()]],
      projectId: [null, Validators.required],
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
        });
    });
  }

  noWhitespaceValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const isWhitespace = (control.value || '').trim().length === 0;
      return isWhitespace ? { whitespace: true } : null;
    };
  }

  get f() {
    return this.createChecklistForm.controls;
  }

  get items(): FormArray {
    return this.createChecklistForm.get('items') as FormArray;
  }

  

 
  submit(): void {
    this.submitted = true;
    if (this.createChecklistForm.invalid) {
      return;
    }
    this.createChecklist();
  }


createChecklist(): void {
  const formVal = this.createChecklistForm.value;

  const payload = {
    checklistName: formVal.checklistName.trim(),
    projectId: formVal.projectId,
    UserId: this.loginUserId,
  };

  this.checklistService.createChecklist(payload).subscribe({
    next: async (res) => {

      this.dialog.closeAll();
      this.alert.successAlert(res.message || 'Checklist created successfully');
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
  reloadCurrentRoute(): void {
    const currentUrl = this.router.url;
    this.router.navigateByUrl('/', { skipLocationChange: true }).then(() => {
      this.router.navigate([currentUrl]);
    });
  }
}
