import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { AssetsService } from 'src/app/services/assets.service';
import { CreateAssetComponent } from '../create-asset/create-asset.component';
import { MatDialog } from '@angular/material/dialog';
import { UserService } from 'src/app/services/user.service';

@Component({
  selector: 'app-asset-details',
  templateUrl: './asset-details.component.html',
  styleUrls: ['./asset-details.component.css'],
})
export class AssetDetailsComponent implements OnInit {
  assetDetailForm!: FormGroup;
  assetId!: string;
  assetName: string = '';
  assetData: any;

  constructor(
    private asset: AssetsService,
    private route: ActivatedRoute,
    private userService: UserService,
    private fb: FormBuilder,
    private router: Router,
    private dialog: MatDialog,
  ) {}
  ngOnInit(): void {
    this.assetDetailForm = this.fb.group({
      assetName: [''],
      assetDescription: [''],
      assetCategory: [''],
      assetSubCategory: [''],
      assetType: [''],
      status: [''],
      location: [''],
    });

    this.assetId = this.route.snapshot.paramMap.get('assetId')!;

    this.getAssetDetails();
  }

  getAssetDetails() {
    this.asset.getAssetById(this.assetId).subscribe({
      next: (res: any) => {
        const data = res;
        this.assetData = data;
        this.assetName = data.assetName;

        this.assetDetailForm.patchValue({
          assetName: data.assetName,
          assetDescription: data.assetDescription,
          assetCategory: data.assetCategoryName,
          assetSubCategory: data.assetSubCategoryName,
          assetType: data.assetTypeName,
          status: data.status,
          location: data.location,
        });
      },
      error: (err: Error) => {
        console.error('Error fetching asset:', err);
      },
    });
  }

  goToEditAssetDialog() {
    const dialogRef = this.dialog.open(CreateAssetComponent, {
      width: '500px',
      data: this.assetData || null,
    });

    dialogRef.afterClosed().subscribe((result: any) => {
      if (result) {
        this.router.navigate(['/home/assetidentification']);
      }
    });
  }
}
