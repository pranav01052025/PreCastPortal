import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialog } from '@angular/material/dialog';
import { Router } from '@angular/router';
import { AlertsService } from 'src/app/services/alerts.service';
import { ChecklistService } from 'src/app/services/checklist.service';
import { ProjectService } from 'src/app/services/project.service';
import { UserService } from 'src/app/services/user.service';

@Component({
  selector: 'app-create-question',
  templateUrl: './create-question.component.html',
  styleUrls: ['./create-question.component.css'],
})
export class CreateQuestionComponent implements OnInit {
  createQuestionChecklistForm!: FormGroup;
  submitted = false;

  email: any;
  loginUserId: any;
  userRole: any;

  allChecklists: any[] = [];
  allCategory: any[] = [];
  itemFile: File | null = null;
  itemPreview: string | null = null;
  itemImageError: string | null = null;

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
    this.createQuestionChecklistForm = this.fb.group({
      checklistIds: [[], Validators.required],
      categoryId: [[], Validators.required],
      question: ['', Validators.required],
      specificationType: [null],
      specValue: [''],
      specYesNo: [null],
      specFrom: [null],
      specTo: [null],
      evaluationMethod: [
        '',
        [Validators.required, Validators.pattern(/.*\S.*/)],
      ],
    });

    const userdetails = JSON.parse(
      localStorage.getItem('User_data_obj') || '{}',
    );
    this.email = userdetails.Email;

    this.userService.GetUserByEmail(this.email).subscribe((res) => {
      this.loginUserId = res[0].userId;
      this.userRole = res[0].userRole;
    });

    this.checklistService.getAllChecklists().subscribe((checklists) => {
      this.allChecklists = checklists;
    });
    this.checklistService.getChecklistCategory().subscribe((categories) => {
      this.allCategory = categories;
    });
  }

  get f() {
    return this.createQuestionChecklistForm.controls;
  }

  onSpecificationTypeChange(): void {
    this.createQuestionChecklistForm.patchValue({
      specValue: '',
      specYesNo: null,
      specFrom: null,
      specTo: null,
    });

    const type = this.f['specificationType'].value;

    ['specYesNo', 'specFrom', 'specTo'].forEach((field) => {
      this.createQuestionChecklistForm.get(field)?.clearValidators();
    });
    if (!type) return;

    if (type === 'yesno') {
      this.createQuestionChecklistForm
        .get('specYesNo')
        ?.setValidators(Validators.required);
    } else if (type === 'fromto') {
      this.createQuestionChecklistForm
        .get('specFrom')
        ?.setValidators(Validators.required);
      this.createQuestionChecklistForm
        .get('specTo')
        ?.setValidators(Validators.required);
    }

    ['specYesNo', 'specFrom', 'specTo'].forEach((field) => {
      this.createQuestionChecklistForm.get(field)?.updateValueAndValidity();
    });
  }

  onImageChange(event: any): void {
    const file: File = event.target.files[0];
    this.itemImageError = null;

    if (!file) return;

    if (file.size >= 50 * 1024 * 1024) {
      this.itemImageError = 'File size should not exceed 50 MB';
      this.itemFile = null;
      this.itemPreview = null;
      event.target.value = '';
      return;
    }

    const allowedTypes = ['image/jpeg', 'image/jpg', 'image/png', 'image/bmp'];
    if (!allowedTypes.includes(file.type)) {
      this.itemImageError = 'Please upload a .JPG, .JPEG, .PNG or .BMP file';
      this.itemFile = null;
      this.itemPreview = null;
      event.target.value = '';
      return;
    }

    this.itemFile = file;

    const reader = new FileReader();
    reader.onload = (e) => {
      this.itemPreview = e.target?.result as string;
    };
    reader.readAsDataURL(file);
  }

  submit(): void {
    this.submitted = true;
    if (this.createQuestionChecklistForm.invalid) return;
    this.createQuestion();
  }

  createQuestion(): void {
    const formVal = this.createQuestionChecklistForm.value;

    const payload = {
      checklistIds: formVal.checklistIds,
      categoryId: formVal.categoryId,
      userId: this.loginUserId,
      question: formVal.question,
      specificationType: formVal.specificationType,
      value: formVal.specificationType === 'textbox' ? formVal.specValue : null,

      yesNo: formVal.specificationType === 'yesno' ? formVal.specYesNo : null,

      fromValue:
        formVal.specificationType === 'fromto' ? formVal.specFrom : null,

      toValue: formVal.specificationType === 'fromto' ? formVal.specTo : null,

      evaluationMethod: formVal.evaluationMethod,
    };

    this.checklistService.createQuestion(payload).subscribe({
      next: async (res) => {
        if (this.itemFile && res.questionId) {
          await this.checklistService.uploadChecklistItemImage(
            this.itemFile,
            res.questionId,
          );
        }

        this.dialog.closeAll();
        this.alert.successAlert(res.message || 'Question created successfully');
      },
      error: (err) => {
        if (err.status === 409) {
          this.alert.errorAlert(err.error?.message);
        } else {
          this.alert.errorAlertWrongCall();
        }
      },
    });
  }
}
