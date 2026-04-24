import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { AlertsService } from 'src/app/services/alerts.service';
import { AssetsService } from 'src/app/services/assets.service';

@Component({
  selector: 'app-create-asset',
  templateUrl: './create-asset.component.html',
  styleUrls: ['./create-asset.component.css'],
})
export class CreateAssetComponent implements OnInit {
  assetForm!: FormGroup;
  submitted = false;
  isEdit = false;

  categories: any[] = [];
  filteredCategories: any[] = [];

  assetTypes: any[] = [];
  filteredAssetTypes: any[] = [];

  subCategories: any[] = [];
  filteredSubCategories: any[] = [];
  statusList: string[] = ['Active', 'Inactive'];

  filteredStatus: string[] = [];

  constructor(
    private fb: FormBuilder,
    private assetService: AssetsService,
    private alert: AlertsService,
    private dialogRef: MatDialogRef<CreateAssetComponent>,
    @Inject(MAT_DIALOG_DATA) public data: any,
  ) {}

  ngOnInit(): void {
    this.isEdit = !!this.data;

    this.assetForm = this.fb.group({
      assetId: [''],
      assetName: ['', Validators.required],
      assetCategory: ['',[Validators.required,this.invalidOptionValidator(this.categories, 'assetCategoryName')]],
      status: ['Active',[Validators.required, this.invalidOptionValidator(this.statusList, '')]],
      location: [''],
      assetSubCategory: ['',[Validators.required,this.invalidOptionValidator(this.subCategories,'assetSubCategoryName')]],
      assetType: ['',[Validators.required,this.invalidOptionValidator(this.assetTypes, 'assetTypeName')]],
      assetDescription: [''],
      manufacturer: [''],
      modelNumber: [''],
    });

    this.filteredStatus = this.statusList;
    this.assetForm.get('status')?.valueChanges.subscribe((value) => {
      if (!value) {
        this.filteredStatus = this.statusList;
      } else {
        const filterValue = value.toLowerCase();
        this.filteredStatus = this.statusList.filter((option) =>
          option.toLowerCase().includes(filterValue),
        );
      }
    });
    
    this.getCategory();
    this.getAssetTypeList();

    this.assetForm.get('assetCategory')?.valueChanges.subscribe((value) => {
      this.filteredCategories = this.filter(
        value,
        this.categories,
        'assetCategoryName',
      );

      const subCtrl = this.assetForm.get('assetSubCategory');
      subCtrl?.setValue(null);
      subCtrl?.markAsTouched(); // 🔥 ADD THIS
      subCtrl?.updateValueAndValidity(); // 🔥 ADD THIS

      this.subCategories = [];
      this.filteredSubCategories = [];

      const selectedCategory =
        typeof value === 'string'
          ? this.categories.find((c) => c.assetCategoryName === value)
          : value;

      if (selectedCategory?.assetCategoryId) {
        this.loadSubCategories(selectedCategory.assetCategoryId);
      }
    });
    this.assetForm.get('assetSubCategory')?.valueChanges.subscribe((value) => {
      this.filteredSubCategories = this.filter(
        value,
        this.subCategories,
        'assetSubCategoryName',
      );
    });

    this.assetForm.get('assetType')?.valueChanges.subscribe((value) => {
      this.filteredAssetTypes = this.filter(
        value,
        this.assetTypes,
        'assetTypeName',
      );
    });

    if (this.isEdit) {
      this.assetForm.patchValue(this.data);

      if (this.data.assetCategory) {
        this.loadSubCategories(this.data.assetCategory, true);
      }
    }
  }

  get f() {
    return this.assetForm.controls;
  }

  getCategory() {
    this.assetService.getCategories().subscribe((res) => {
      this.categories = res;
      this.filteredCategories = res;

      if (this.isEdit && this.data.assetCategory) {
        const selectedCategory = this.categories.find(
          (c) => c.assetCategoryId === this.data.assetCategory,
        );
        this.assetForm.patchValue({
          assetCategory: selectedCategory,
        });
        if (selectedCategory) {
          this.loadSubCategories(selectedCategory.assetCategoryId, true);
        }
      }
    });
  }

  onlyText(event: KeyboardEvent) {
    const charCode = event.key.charCodeAt(0);

    if (!/[a-zA-Z\s]/.test(event.key)) {
      event.preventDefault();
    }
  }

  getAssetTypeList() {
    this.assetService.getAssetTypeList().subscribe((res) => {
      this.assetTypes = res;
      this.filteredAssetTypes = res;

      if (this.isEdit && this.data.assetType) {
        const selectedType = this.assetTypes.find(
          (t) => t.assetTypeId === this.data.assetType,
        );
        this.assetForm.patchValue({
          assetType: selectedType,
        });
      }
      this.assetForm
        .get('assetType')
        ?.setValidators([
          Validators.required,
          this.invalidOptionValidator(this.assetTypes, 'assetTypeName'),
        ]);
      this.assetForm.get('assetType')?.updateValueAndValidity();
    });
  }

  invalidOptionValidator(list: any[], key: string) {
    return (control: any) => {
      if (!control.value) return null;

      const value = control.value;
      if (typeof value === 'object') return null;

      const isValid = list.some((item) => {
        if (typeof item === 'string') {
          return item.toLowerCase() === value.toLowerCase();
        }
        return item[key]?.toLowerCase() === value.toLowerCase();
      });

      return isValid ? null : { invalidOption: true };
    };
  }

  filter(value: any, list: any[], key: string): any[] {
    const filterValue = (typeof value === 'string' ? value : '')?.toLowerCase();

    return list.filter((option) => {
      if (typeof option === 'string') {
        return option.toLowerCase().includes(filterValue);
      }
      return option[key]?.toLowerCase().includes(filterValue);
    });
  }

  loadSubCategories(categoryId: string, isEdit = false) {
    this.assetService.getSubCategories(categoryId).subscribe((res) => {
      this.subCategories = res;
      this.filteredSubCategories = res;

      if (isEdit) {
        const selected = this.subCategories.find(
          (x) => x.assetSubCategoryId === this.data.assetSubCategory,
        );

        this.assetForm.patchValue({
          assetSubCategory: selected,
        });
      }
    });
  }

  displayCategory(category: any): string {
    return category ? category.assetCategoryName : '';
  }

  displaySubCategory(sub: any): string {
    return sub ? sub.assetSubCategoryName : '';
  }

  displayAssetType(type: any): string {
    return type ? type.assetTypeName : '';
  }

  showAllStatus() {
    this.filteredStatus = this.statusList;
  }

  submit() {
    this.submitted = true;

    if (this.assetForm.invalid) {
      this.assetForm.markAllAsTouched();
      return;
    }

    const payload = {
      ...this.assetForm.value,
      assetCategory:
        this.assetForm.value.assetCategory?.assetCategoryId ||
        this.assetForm.value.assetCategory,
      assetSubCategory:
        this.assetForm.value.assetSubCategory?.assetSubCategoryId ||
        this.assetForm.value.assetSubCategory,
      assetType:
        this.assetForm.value.assetType?.assetTypeId ||
        this.assetForm.value.assetType,
    };

    if (this.isEdit) {
      payload['id'] = this.data.id;

      this.assetService.updateAsset(payload).subscribe({
        next: (res: any) => {
          this.alert.successAlert(res?.message || 'Asset updated successfully');
          this.dialogRef.close(true);
        },
        error: (err) => {
          this.alert.errorAlert(err?.error?.message || 'Error updating asset');
        },
      });
    } else {
      this.assetService.createAsset(payload).subscribe({
        next: (res: any) => {
          this.alert.successAlert(res?.message || 'Asset created successfully');
          this.dialogRef.close(true);
        },
        error: (err) => {
          this.alert.errorAlert(err?.error?.message || 'Error creating asset');
        },
      });
    }
  }
}
