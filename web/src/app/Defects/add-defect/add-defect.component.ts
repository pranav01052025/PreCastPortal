import { Component, ElementRef, Inject, OnInit, ViewChild } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ValidationErrors, Validators } from '@angular/forms';

import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { Observable, of } from 'rxjs';
import { startWith, map, skip } from 'rxjs/operators';
import { AlertsService } from 'src/app/services/alerts.service';

import { ErrorStateMatcher } from '@angular/material/core';
import { FormControl, FormGroupDirective, NgForm } from '@angular/forms';
import { DefectService } from 'src/app/services/defect.service';

export class CustomErrorStateMatcher implements ErrorStateMatcher {
  isErrorState(control: FormControl | null, form: FormGroupDirective | NgForm | null): boolean {
    return !!(control && control.invalid && control.touched);
  }
}

@Component({
  selector: 'app-add-defect',
  templateUrl: './add-defect.component.html',
  styleUrls: ['./add-defect.component.css']
})
export class AddDefectComponent implements OnInit {
  @ViewChild('fileInput') fileInput!: ElementRef;
  assets: any[] = [];
  assetList: any[] = [];
  filteredAssets!: Observable<any[]>;
  form: FormGroup;
  usersList: any;
  severityList = ['Low', 'Medium', 'High'];
  statusList = ['Open', 'In Progress', 'Closed'];
  filteredSeverityList!: Observable<string[]>;
  filteredStatusList!: Observable<string[]>;
  filteredUsers!: Observable<any[]>;
  isEditMode: boolean = false;
  loggedInUserID: any;
  selectedFiles: File[] = [];
  selectedFileNames: string[] = [];
  existingAttachments: any[] = [];
  projectsList: any[] = [];
  matcher = new CustomErrorStateMatcher();

  filteredProjects!: Observable<any[]>;
  attachmentsList: any[] = [];
  baseUrl = 'https://localhost:7074/';
  constructor(
    private fb: FormBuilder,
    private service: DefectService,
    private dialogRef: MatDialogRef<AddDefectComponent>,
    private alert: AlertsService,
    @Inject(MAT_DIALOG_DATA) public data: any

  ) {
    this.dialogRef.disableClose = true;

    this.form = this.fb.group({
      id: [''],
      title: ['', Validators.required],
      DefectDescription: [''],
      severity: ['', [Validators.required, this.autocompleteStringValidator(this.severityList)]],
      status: ['Open', [Validators.required, this.autocompleteStringValidator(this.statusList)]],
      projectId: ['', [Validators.required, this.validateProjectSelection.bind(this)]],
      assignedTo: ['', [Validators.required, this.validateUserSelection]],
      assetId: ['', [Validators.required, this.validateAssetSelection.bind(this)]]
    });
  }

  // ngOnInit(): void {
  //   this.filteredAssets = this.form.get('assetId')!.valueChanges.pipe(
  //     startWith(''),
  //     map(value => {
  //       const text = typeof value === 'string' ? value : '';
  //       return this._filterAssets(text || '');
  //     })
  //   );
  //   this.form.get('projectId')?.valueChanges
  //     .pipe(skip(1))
  //     .subscribe(() => {
  //       this.form.get('projectId')?.markAsTouched();
  //     });
  //   this.form.get('assetId')?.valueChanges
  //     .pipe(skip(1))
  //     .subscribe(() => {
  //       this.form.get('assetId')?.markAsTouched();
  //     });

  //   this.filteredProjects = this.form.get('projectId')!.valueChanges.pipe(
  //     startWith(''),
  //     map(value => {
  //       const text = typeof value === 'string' ? value : '';
  //       return this._filterProjects(text || '');
  //     })
  //   );
  //   this.loggedInUserID = localStorage.getItem('userId')

  //   this.getUsers();
  //   this.getProjects();
  //   this.getAssets();
  //   if (this.data) {
  //     this.isEditMode = true;
  //     this.form.patchValue({
  //       id: this.data.id,
  //       title: this.data.defectTitle,
  //       description: this.data.defectDescription,
  //       severity: this.data.severity,
  //       status: this.data.status,
  //       assignedTo: this.data.assignedTo,
  //       assetId: this.data.assetId,
  //       projectId: this.data.projectId
  //     });

  //     this.attachmentsList = this.data.defectAttachment;
  //   }

  //   this.setupFilters();

  // }

  ngOnInit(): void {

    // ✅ FIXED: Asset search working properly
    this.filteredAssets = this.form.get('assetId')!.valueChanges.pipe(
      startWith(''),
      map(value => this._filterAssets(value))
    );

    // mark touched for validation
    // this.form.get('projectId')?.valueChanges
    //   .pipe(skip(1))
    //   .subscribe(() => {
    //     this.form.get('projectId')?.markAsTouched();
    //   });

    this.form.get('assetId')?.valueChanges
      .pipe(skip(1))
      .subscribe(() => {
        this.form.get('assetId')?.markAsTouched();
      });

    // Project filter
    this.filteredProjects = this.form.get('projectId')!.valueChanges.pipe(
      startWith(''),
      map(value => this._filterProjects(value))
    );

    this.loggedInUserID = localStorage.getItem('userId');

    // API calls
    this.getUsers();
    this.getProjects();
    this.getAssets();


    // Edit mode patch
    if (this.data) {
      this.isEditMode = true;
      this.form.patchValue({
        id: this.data.id,
        title: this.data.defectTitle,
        DefectDescription: this.data.defectDescription,
        severity: this.data.severity,
        status: this.data.status,
        assignedTo: this.data.assignedTo,
        assetId: this.data.assetId,
        projectId: this.data.projectId
      });

      this.attachmentsList = this.data.defectAttachment;
    }

    // Setup other filters
    this.setupFilters();
  }
  openAssetPanel(trigger: any) {
    setTimeout(() => {
      trigger.openPanel();
    });
  }

  openProjectPanel(trigger: any) {
    setTimeout(() => {
      trigger.openPanel();
    });
  }
  // Transforms the ID back into a Name for the input field display
  displayAsset = (assetId: any): string => {
    const asset = this.assetList.find(x => x.assetId === assetId);
    return asset ? asset.assetName : (typeof assetId === 'string' ? assetId : '');
  };

displayUser = (user: any): string => {
  return typeof user === 'string' ? user : user?.fullName || '';
};

  // Forces the list to show when the user clicks the box
  showAllAssets() {
    const currentVal = this.form.get('assetId')?.value;
    this.filteredAssets = of(this._filterAssets(currentVal));
  }
  displayProject = (projectId: any): string => {
    const project = this.projectsList.find(x => x.projectId === projectId);
    return project ? project.projectName : (typeof projectId === 'string' ? projectId : '');
  };

  getUsers() {
    this.service.getUsers().subscribe((res: any) => {
      this.usersList = res || [];
       this.filteredUsers = this.form.get('assignedTo')!.valueChanges.pipe(
      startWith(''),
      map(value => this.filterUsers(value))
    );
  
    });
  }
  //till 16. working
  private _filterAssets(value: any): any[] {
    // If the list hasn't loaded yet, return empty
    if (!this.assetList || this.assetList.length === 0) return [];

    // Determine what to search for
    let filterValue = '';

    if (typeof value === 'string') {
      // User is typing
      filterValue = value.toLowerCase();
    } else if (typeof value === 'number') {
      // An item is selected (ID). We find the name so the filter 
      // doesn't result in an empty list while the dropdown closes.
      const selected = this.assetList.find(a => a.assetId === value);
      filterValue = selected ? selected.assetName.toLowerCase() : '';
    }

    // If input is empty, show everything
    if (!filterValue) return this.assetList;

    return this.assetList.filter(asset =>
      asset.assetName.toLowerCase().includes(filterValue)
    );
  }


  private _filterProjects(value: any): any[] {
    if (!this.projectsList || this.projectsList.length === 0) return [];

    let filterValue = '';
    if (typeof value === 'string') {
      filterValue = value.toLowerCase();
    } else if (typeof value === 'number') {
      // If it's a number (the ID), find the name so the filter doesn't break
      const selected = this.projectsList.find(p => p.projectId === value);
      filterValue = selected ? selected.projectName.toLowerCase() : '';
    }

    // Show all if empty
    if (!filterValue) return this.projectsList;

    return this.projectsList.filter(p =>
      p.projectName.toLowerCase().includes(filterValue)
    );
  }

  getProjects() {
    this.service.getProjects().subscribe((res: any[]) => {
      // Unique filter
      const uniqueProjects = res.filter(
        (v, i, a) => a.findIndex(t => t.projectId === v.projectId) === i
      );

      this.projectsList = uniqueProjects;

      // 🔥 CRITICAL: Trigger the filter to recognize the new data
      this.form.get('projectId')?.updateValueAndValidity();

      if (this.data) {
        this.form.patchValue({ projectId: this.data.projectId });
      }
    });
  }

  deleteAttachment(file: any) {

    this.alert.alertForDelete().subscribe(result => {

      if (result.isConfirmed) {

        this.service.deleteAttachment(file.id).subscribe({
          next: (res: any) => {

            this.alert.successAlert(res.message || 'Deleted successfully');
            this.attachmentsList = this.attachmentsList.filter((x: any) => x.id !== file.id);
            this.attachmentsList = [...this.attachmentsList];
          },
          error: () => {
            this.alert.errorAlert('Error deleting file');
          }
        });

      }

    });
  }

  removeSelectedFile(index: number) {
    this.selectedFiles.splice(index, 1);

    this.fileInput.nativeElement.value = '';


  }


  setupFilters() {
    this.filteredSeverityList = this.form.get('severity')!.valueChanges.pipe(
      startWith(this.form.get('severity')!.value || ''),
      map(value => this.filterArray(value, this.severityList))
    );
    this.filteredStatusList = this.form.get('status')!.valueChanges.pipe(
      startWith(this.form.get('status')!.value || ''),
      map(value => this.filterArray(value, this.statusList))
    );
 
  }

  filterArray(value: string, list: string[]): string[] {
    const filterValue = (value || '').toLowerCase();
    return list.filter(option => option.toLowerCase().includes(filterValue));
  }

  filterUsers(value: any): any[] {
    if (!this.usersList) return [];

    let filterValue = '';

    if (typeof value === 'string') {
      filterValue = value.toLowerCase();
    } else if (value && value.fullName) {
      filterValue = value.fullName.toLowerCase();
    }

    if (!filterValue) return this.usersList;

    return this.usersList.filter((user: any) =>
      user.fullName.toLowerCase().includes(filterValue)
    );
  }

  onFilesSelect(event: any) {
    const files: FileList = event.target.files;

    if (files && files.length > 0) {
      const newFiles = Array.from(files);
      this.selectedFiles = [...this.selectedFiles, ...newFiles];
    }

    this.fileInput.nativeElement.value = '';
  }
  getAssets() {
    this.service.getAssets().subscribe((res: any[]) => {
      this.assetList = res || [];

      // 3. CRITICAL: This triggers the filteredAssets pipe to run 
      // now that assetList actually has data.
      this.form.get('assetId')?.updateValueAndValidity();

      if (this.data) {
        this.form.patchValue({ assetId: this.data.assetId });
      }
    });
  }
  showAllProjects() {
    const currentVal = this.form.get('projectId')?.value;
    this.filteredProjects = of(this._filterProjects(currentVal));
  }
  submit() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const formData = new FormData();
    const formValues = this.form.value;

    // ================= UPDATED ID EXTRACTION LOGIC =================
    // Extract Project ID: Handles Selection (object/number) or Manual Typing (string)
    let projectId = formValues.projectId;
    if (typeof projectId === 'string') {
      const project = this.projectsList.find(p =>
        p.projectName.toLowerCase() === projectId.toLowerCase()
      );
      projectId = project ? project.projectId : projectId;
    } else if (projectId && typeof projectId === 'object') {
      projectId = projectId.projectId;
    }

    // Extract Asset ID: Handles Selection or Manual Typing
    let assetId = formValues.assetId;
    if (typeof assetId === 'string') {
      const asset = this.assetList.find(a =>
        a.assetName.toLowerCase() === assetId.toLowerCase()
      );
      assetId = asset ? asset.assetId : assetId;
    } else if (assetId && typeof assetId === 'object') {
      assetId = assetId.assetId;
    }
    // ==============================================================

    formData.append('Title', formValues.title || '');
    formData.append('DefectDescription', formValues.DefectDescription || '');
    formData.append('Severity', formValues.severity || '');
    formData.append('AssignedTo', formValues.assignedTo || '');
    formData.append('Status', formValues.status || 'Open');
    formData.append('RecBy', this.loggedInUserID);



    if (projectId) formData.append('ProjectId', projectId);
    if (assetId) formData.append('AssetId', assetId);

    if (this.selectedFiles?.length) {
      this.selectedFiles.forEach(file => formData.append('Files', file));
    }

    formData.append('RecBy', this.loggedInUserID);

    if (this.isEditMode) {
      formData.append('Id', formValues.id);
      formData.append('Status', formValues.status);

      this.service.updateDefect(formData).subscribe({
        next: (res: any) => {
          this.alert.successAlert('Defect Updated Successfully');
          this.dialogRef.close(true);
        },
        error: (err) => {
          console.error('Update Defect Error:', err);
          this.alert.errorAlert('Error updating defect');
        }
      });

    } else {

      formData.append('Status', formValues.status || 'Open');

      this.service.createDefect(formData).subscribe({
        next: (res: any) => {
          this.alert.successAlert('Defect Created Successfully');
          this.dialogRef.close(true);
        },
        error: (err) => {
          console.error('Create Defect Error:', err);
          this.alert.errorAlert('Error creating defect');
        }
      });
    }
  }

  close() {
    this.dialogRef.close(false);

  }

  showAllSeverity() {
    this.filteredSeverityList = this.form.get('severity')!.valueChanges.pipe(
      startWith(''),
      map(() => this.severityList.slice())
    );
  }

  showAllStatus() {
    this.filteredStatusList = this.form.get('status')!.valueChanges.pipe(
      startWith(''),
      map(() => this.statusList.slice())
    );
  }

showAllUsers() {
  const control = this.form.get('assignedTo');
  control?.setValue(control.value || '');
}

  private autocompleteStringValidator(list: string[]): any {
    return (control: any) => {
      if (!control.value) return null;
      return list.includes(control.value)
        ? null
        : { invalidAutocompleteString: true };
    };
  }


  private validateProjectSelection(control: any): any {
    const value = control.value;
    if (!value) return null;

    if (!this.projectsList || this.projectsList.length === 0) return null;


    const isValid = this.projectsList.some(p =>
      p.projectId === value ||
      p.projectName.toLowerCase() === value.toString().toLowerCase()
    );

    return isValid ? null : { invalidProject: true };
  }
  private validateAssetSelection(control: any): any {
    const value = control.value;
    if (!value) return null;

    if (!this.assetList || this.assetList.length === 0) return null;

    // Check if value matches an assetId (number) OR an assetName (string)
    const isValid = this.assetList.some(asset =>
      asset.assetId === value ||
      asset.assetName.toLowerCase() === value.toString().toLowerCase()
    );

    return isValid ? null : { invalidAsset: true };
  }

 validateUserSelection = (control: AbstractControl): ValidationErrors | null => {
  const value = control.value;

  if (!value) return null;
  if (!this.usersList || this.usersList.length === 0) return null;

  const isValid = this.usersList.some((user:any) =>
    user.fullName.toLowerCase() === value.toString().toLowerCase()
  );

  return isValid ? null : { invalidUser: true };
};
}