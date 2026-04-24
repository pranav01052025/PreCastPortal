import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialog } from '@angular/material/dialog';
import { Router } from '@angular/router';
import { AlertsService } from 'src/app/services/alerts.service';
import { ChecklistService } from 'src/app/services/checklist.service';
import { ProjectService } from 'src/app/services/project.service';
import { UserService } from 'src/app/services/user.service';

@Component({
  selector: 'app-edit-question',
  templateUrl: './edit-question.component.html',
  styleUrls: ['./edit-question.component.css'],
})
export class EditQuestionComponent implements OnInit {
  editChecklistForm!: FormGroup;
  submitted = false;
  isLoading = false;

  email: any;
  loginUserId: any;
  userRole: any;

  checklistItemId: any;
  existingData: any;

  allChecklists: any[] = [];
  allCategory: any[] = [];
  itemFiles: File[] = [];
  itemPreviews: string[] = [];
  itemImageErrors: string[] = [];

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
    this.checklistItemId =
      data?.checklistId ??
      data?.checklistData?.checklistItemId ??
      data?.checklistData?.ChecklistItemId;
    this.existingData = data?.checklistData;
  }

  // ngOnInit(): void {
  //   this.editChecklistForm = this.fb.group({
  //     checklistIds:      [[], Validators.required],
  //     categoryId: [[],Validators.required],
  //     question:          ['', Validators.required],
  //     specificationType: [null],
  //     specValue:         [''],
  //     specYesNo:         [null],
  //     specFrom:          [null],
  //     specTo:            [null],
  //     evaluationMethod:  ['', [Validators.required, Validators.pattern(/.*\S.*/)]],
  //   });

  //   const userdetails = JSON.parse(localStorage.getItem('User_data_obj') || '{}');
  //   this.email = userdetails.Email;

  //   this.userService.GetUserByEmail(this.email).subscribe((res) => {
  //     this.loginUserId = res[0].userId;
  //     this.userRole    = res[0].userRole;
  //   });

  //   this.checklistService.getAllChecklists().subscribe((checklists) => {
  //     this.allChecklists = checklists;
  //     this.loadQuestionById();
  //   });
  //    this.checklistService.getChecklistCategory().subscribe((categories) => {
  //     this.allCategory = categories;
  //   });
  // }

  ngOnInit(): void {
    this.editChecklistForm = this.fb.group({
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

    this.checklistService.getChecklistCategory().subscribe((categories) => {
      this.allCategory = categories;
    });

    // Step 1: load user's checklists first
    this.checklistService.getAllChecklists().subscribe((checklists) => {
      this.allChecklists = checklists;

      // Step 2: load the question
      if (!this.checklistItemId) {
        this.populateForm(this.existingData);
        return;
      }

      this.checklistService.getQuestionById(this.checklistItemId).subscribe({
        next: (data) => {
          const existingIds: string[] =
            data.ChecklistIds || data.checklistIds || [];

          // Step 3: find which checklist IDs are missing from user's list
          const missingIds = existingIds.filter(
            (id) => !this.allChecklists.some((cl) => cl.checklistId === id),
          );

          if (missingIds.length > 0) {
            // Step 4: fetch all checklists to get names for missing ones only

    
            this.checklistService
              .getAllChecklistsForAdmin()
              .subscribe((allCl) => {
                 console.log('getAllChecklistsForAdmin response:', allCl); // ADD THIS
                const missingChecklists = allCl.filter((cl) =>
                  missingIds.includes(cl.checklistId),
                );
                // Step 5: merge only missing ones into dropdown
                this.allChecklists = [
                  ...this.allChecklists,
                  ...missingChecklists,
                ];
                this.populateForm(data);
              });
          } else {
            this.populateForm(data);
          }
        },
        error: () => this.populateForm(this.existingData),
      });
    });
  }
  loadQuestionById(): void {
    if (!this.checklistItemId) {
      this.populateForm(this.existingData);
      return;
    }

    this.checklistService.getQuestionById(this.checklistItemId).subscribe({
      next: (data) => this.populateForm(data),
      error: () => this.populateForm(this.existingData),
    });
  }

  populateForm(data: any): void {
    if (!data) return;
    console.log('populateForm data:', data); // ADD THIS
    console.log('allChecklists:', this.allChecklists); // ADD THIS
    const specificationType = data.specificationType ?? null;

    this.editChecklistForm.patchValue({
      checklistIds: data.checklistIds || data.ChecklistIds || [],
      question: data.question || data.Question || '',
      categoryId: data.categoryId || '',
      specificationType,
      specValue: data.value || data.Value || '',
      specYesNo: data.yesNo ?? data.YesNo ?? null,
      specFrom: data.fromValue ?? data.FromValue ?? null,
      specTo: data.toValue ?? data.ToValue ?? null,
      evaluationMethod: data.evaluationMethod || data.EvaluationMethod || '',
    });

    this.applySpecValidators(specificationType);

    this.itemFiles = [];
    this.itemPreviews = data.imageUrl
      ? [this.checklistService.getImageUrl(data.imageUrl)].filter(
          (v): v is string => !!v,
        )
      : [];
    this.itemImageErrors = [];
  }

  get f() {
    return this.editChecklistForm.controls;
  }

  onSpecificationTypeChange(): void {
    this.editChecklistForm.patchValue({
      specValue: '',
      specYesNo: null,
      specFrom: null,
      specTo: null,
    });
    this.applySpecValidators(this.f['specificationType'].value);
  }

  private applySpecValidators(type: string | null): void {
    ['specYesNo', 'specFrom', 'specTo'].forEach((field) => {
      this.editChecklistForm.get(field)?.clearValidators();
      this.editChecklistForm.get(field)?.updateValueAndValidity();
    });

    if (!type) return;

    if (type === 'yesno') {
      this.editChecklistForm
        .get('specYesNo')
        ?.setValidators(Validators.required);
    } else if (type === 'fromto') {
      this.editChecklistForm
        .get('specFrom')
        ?.setValidators(Validators.required);
      this.editChecklistForm.get('specTo')?.setValidators(Validators.required);
    }

    ['specYesNo', 'specFrom', 'specTo'].forEach((field) => {
      this.editChecklistForm.get(field)?.updateValueAndValidity();
    });
  }

  onImageChange(event: any): void {
    const file: File = event.target.files[0];
    if (!file) return;

    if (file.size >= 50 * 1024 * 1024) {
      this.itemImageErrors = ['File size should not exceed 50 MB'];
      return;
    }
    const allowedTypes = ['image/jpeg', 'image/jpg', 'image/png', 'image/bmp'];
    if (!allowedTypes.includes(file.type)) {
      this.itemImageErrors = ['Please upload a .JPG, .JPEG, .PNG or .BMP file'];
      return;
    }

    this.itemImageErrors = [];
    this.itemFiles = [...this.itemFiles, file];
    const reader = new FileReader();
    reader.onload = (e) => {
      this.itemPreviews = [...this.itemPreviews, e.target?.result as string];
    };
    reader.readAsDataURL(file);
  }

  removeItemImage(imgIndex: number): void {
    this.itemFiles.splice(imgIndex, 1);
    this.itemPreviews.splice(imgIndex, 1);
  }

  submit(): void {
    this.submitted = true;
    if (this.editChecklistForm.invalid) return;
    this.updateQuestion();
  }

  updateQuestion(): void {
    this.isLoading = true;
    const formVal = this.editChecklistForm.value;

    const payload = {
      checklistItemId: this.checklistItemId,
      checklistIds: formVal.checklistIds,
      categoryId: formVal.categoryId,
      userId: this.loginUserId,
      question: formVal.question,
      specificationType: formVal.specificationType || null,
      value: formVal.specValue || null,
      yesNo: formVal.specYesNo,
      fromValue: formVal.specFrom,
      toValue: formVal.specTo,
      evaluationMethod: formVal.evaluationMethod,
      imageUrl:
        this.itemFiles.length > 0
          ? null
          : this.itemPreviews.length > 0
            ? this.getRelativeUrl(this.itemPreviews[0])
            : null,
    };

    this.checklistService.updateQuestion(payload).subscribe({
      next: async (res) => {
        await this.uploadPendingImages(res.questionId);
        this.isLoading = false;
        this.dialog.closeAll();
        this.alert.successAlert(res.message || 'Question updated successfully');
      },
      error: () => {
        this.isLoading = false;
        this.alert.errorAlertWrongCall();
      },
    });
  }

  private async uploadPendingImages(itemId: string): Promise<void> {
    if (!this.itemFiles.length || !itemId) return;
    try {
      if (this.itemFiles.length === 1) {
        await this.checklistService.uploadChecklistItemImage(
          this.itemFiles[0],
          itemId,
        );
      } else {
        await this.checklistService.uploadMultipleChecklistImages(
          this.itemFiles,
          this.itemFiles.map(() => itemId),
        );
      }
    } catch (err) {
      console.error('Image upload error:', err);
      this.alert.successAlert(
        'Question saved. Some images could not be uploaded.',
      );
    }
  }

  private getRelativeUrl(url: string | null): string | null {
    if (!url) return null;
    if (url.startsWith('data:')) return null;
    try {
      const u = new URL(url);
      return u.pathname.replace(/^\//, '');
    } catch {
      return url;
    }
  }
}
