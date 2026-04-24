import { Component, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { AlertsService } from 'src/app/services/alerts.service';
import { AssetsService } from 'src/app/services/assets.service';
import { CreateAssetComponent } from '../create-asset/create-asset.component';
import * as XLSX from 'xlsx-js-style';
import { Router } from '@angular/router';

@Component({
  selector: 'app-assets',
  templateUrl: './assets.component.html',
  styleUrls: ['./assets.component.css'],
})
export class AssetsComponent implements OnInit {
  assetData: any = [];
  filteredAssets: any[] = [];
  categoryList: any;
  subCategoryList: any[] = [];
  assetTypeList: any[] = [];

  filter = {
    assetName: '',
    category: '',
    subCategory: '',
    status: '',
    assetType: '',
  };

  page: number = 1;
  pageSize: number = 10;
  totalItems: number = 0;

  isGlobalSearch = true;
  email: any;

  sortKey: string = '';
  sortReverse: boolean = false;
  lastAppliedFilter: any;
  userObj: any;
  obj: any;
  loginUserId: any;
  loggedInUserCompany: any;
  userRole: any;
  SelectedUser: any;
  SelectedCompany: any;

  constructor(
    private asset: AssetsService,
    private alert: AlertsService,
    private dialog: MatDialog,
    private router: Router,
  ) {}
  ngOnInit(): void {
    this.loadInitialData();
    this.getUserData();
  }

  loadInitialData() {
    this.getUserData();

    Promise.all([
      this.asset.getCategories().toPromise(),
      this.asset.getAssetTypeList().toPromise(),
    ]).then(([categories, types]) => {
      this.categoryList = categories;
      this.assetTypeList = types;
      this.getAllAssetData();
    });
  }

  fetchAssets(filterData: any) {
    return this.asset.getAllAssetFilterData(filterData);
  }

  getAllAssetData() {
    const payload = this.getFilterPayload();
    this.fetchAssets(payload).subscribe((res: any) => {
      this.handleAssetResponse(res);
    });
  }

  getFilterPayload(isExport = false) {
    return {
      assetName: this.filter.assetName || null,
      assetCategoryId: this.filter.category || null,
      assetSubCategoryId: this.filter.subCategory || null,
      assetTypeId: this.filter.assetType || null,
      status: this.filter.status || null,
      pageNumber: isExport ? 1 : this.page,
      itemsPerPage: isExport ? this.totalItems : this.pageSize,
    };
  }

  handleAssetResponse(res: any) {
    this.assetData = res.assetData || [];
    this.assetData.sort(
      (a: any, b: any) =>
        new Date(b.createdDate).getTime() - new Date(a.createdDate).getTime(),
    );
    this.filteredAssets = [...this.assetData];
    this.totalItems = res.totalRecords || 0;
  }

  getCategories() {
    this.asset.getCategories().subscribe({
      next: (res: any) => {
        this.categoryList = res;
      },
      error: (err) => {
        this.alert.errorAlert(err);
      },
    });
  }

  getAssetTypes() {
    this.asset.getAssetTypeList().subscribe({
      next: (res: any) => {
        this.assetTypeList = res;
      },
      error: (err) => {
        this.alert.errorAlert(err);
      },
    });
  }

  getSubCategories(categoryId: string) {
    this.filter.subCategory = '';
    this.asset.getSubCategories(categoryId).subscribe({
      next: (res: any) => {
        this.subCategoryList = res;
      },
      error: (err) => {
        this.alert.errorAlert(err);
      },
    });
  }

  //   filterAsset(event: any) {
  //   const value = event.target.value.toLowerCase();

  //   this.assetData = this.filteredAssets.filter(a =>
  //     a.assetName.toLowerCase().includes(value) ||
  //     a.assetCategory.toLowerCase().includes(value) ||
  //     a.assetSubCategory.toLowerCase().includes(value) ||
  //     a.assetDescription.toLowerCase().includes(value) ||
  //     a.assetType.toLowerCase().includes(value) ||
  //     a.status.toLowerCase().includes(value)
  //   );
  // }

  openDialog(asset?: any) {
    const dialogRef = this.dialog.open(CreateAssetComponent, {
      disableClose: true,
      width: '500px',
      data: asset || null,
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        this.page = 1;
        this.getAllAssetData();
      }
    });
  }

  deleteAsset(id: string) {
    this.alert.alertForDelete().subscribe((result) => {
      if (result.isConfirmed) {
        this.asset.deleteAsset(id).subscribe({
          next: () => {
            this.alert.successAlert('Asset deleted successfully');
            this.getAllAssetData();
          },
          error: () => {
            this.alert.errorAlert('Failed to delete asset');
          },
        });
      }
    });
  }

  sort(key: string) {
    if (key === 'srno') return;
    this.sortReverse = this.sortKey === key ? !this.sortReverse : false;
    this.sortKey = key;
    this.filteredAssets = [...this.filteredAssets].sort((a, b) => {
      const valA = (a[key] || '').toString().toLowerCase();
      const valB = (b[key] || '').toString().toLowerCase();
      return this.sortReverse
        ? valB.localeCompare(valA)
        : valA.localeCompare(valB);
    });
  }

  getSortClass(key: string) {
    return {
      'bi-sort-up': this.sortKey === key && this.sortReverse,
      'bi-sort-down': this.sortKey === key && !this.sortReverse,
    };
  }

  toggleGlobalSearch() {
    this.isGlobalSearch = !this.isGlobalSearch;
  }

  onCategoryChange(categoryId: string) {
    this.filter.category = categoryId;
    this.filter.subCategory = '';
    this.getSubCategories(categoryId);
  }

  onSubCategoryChange(subCategoryId: string) {
    this.filter.subCategory = subCategoryId;
    this.getAllAssetFilters(true);
  }

  getAllAssetFilters(flag = false) {
    if (flag) this.page = 1;
    const isEmpty =
      !this.filter.assetName &&
      !this.filter.category &&
      !this.filter.subCategory &&
      !this.filter.assetType &&
      !this.filter.status;

    if (isEmpty) {
      this.getAllAssetData();
      return;
    }

    const filterData = {
      assetName: this.filter.assetName || null,
      assetCategoryId: this.filter.category || null,
      assetSubCategoryId: this.filter.subCategory || null,
      assetTypeId: this.filter.assetType || null,
      status: this.filter.status || null,
      pageNumber: this.page,
      itemsPerPage: this.pageSize,
    };
    this.lastAppliedFilter = filterData;
    this.asset.getAllAssetFilterData(filterData).subscribe({
      next: (res: any) => {
        this.assetData = res.assetData;
        this.filteredAssets = [...this.assetData];
        this.totalItems = res.totalRecords;
      },
    });
  }

  ResetData() {
    this.filter = {
      assetName: '',
      category: '',
      subCategory: '',
      status: '',
      assetType: '',
    };

    this.subCategoryList = [];
    this.page = 1;

    this.getAllAssetData();
  }

  exportExcel() {
    const payload = this.getFilterPayload(true);

    this.fetchAssets(payload).subscribe((res: any) => {
      if (!res?.assetData?.length) {
        this.alert.warningAlert('No records available to export.');
        return;
      }

      const data = res.assetData;

      const wsData: any[][] = [];

      // ===== TITLE =====
      wsData.push(['', '', 'Inspection Record']);
      wsData.push(['', '', 'Asset Inspection']);

      wsData.push([]);

      // ===== HEADER =====

      wsData.push([
        'Inspection Name:',
        'Asset Inspection Report',
        '',
        'Inspection Date:',
        new Date().toLocaleDateString(),
      ]);

      wsData.push(['Inspector Name:', '', '', 'Status:', '']);

      wsData.push([]);

      // ===== TABLE HEADER  =====
      wsData.push([
        'Asset Name',
        'Category',
        'Subcategory',
        'Description',
        'Asset Type',
      ]);

      // ===== TABLE DATA =====
      data.forEach((a: any) => {
        wsData.push([
          a.assetName,
          a.assetCategoryName,
          a.assetSubCategoryName,
          a.assetDescription || '-',
          a.assetTypeName,
        ]);
      });

      wsData.push([]);

      // ===== FOOTER =====
      wsData.push(['Prepared By', '', '', 'Checked By', '']);
      wsData.push(['QC Inspector', '', '', 'QA Engineer', '']);

      // ===== CREATE SHEET =====
      const ws = XLSX.utils.aoa_to_sheet(wsData);

      // ===== MERGES =====
      ws['!merges'] = [
        // ===== TITLE CENTER =====
        { s: { r: 0, c: 2 }, e: { r: 0, c: 4 } },
        { s: { r: 1, c: 2 }, e: { r: 1, c: 4 } },

        // ===== HEADER =====
        { s: { r: 3, c: 1 }, e: { r: 3, c: 2 } }, // Inspection Name value
        { s: { r: 4, c: 1 }, e: { r: 4, c: 2 } }, // Inspector Name value

        // ===== FOOTER =====
        {
          s: { r: wsData.length - 2, c: 0 },
          e: { r: wsData.length - 2, c: 0 },
        },
        {
          s: { r: wsData.length - 2, c: 3 },
          e: { r: wsData.length - 2, c: 3 },
        },
      ];

      // ===== AUTO WIDTH =====
      ws['!cols'] = [
        { wch: 25 },
        { wch: 25 },
        { wch: 25 },
        { wch: 30 },
        { wch: 20 },
      ];

      // ===== FULL BORDER + STYLING =====
      const range = XLSX.utils.decode_range(ws['!ref'] || '');

      for (let R = range.s.r; R <= range.e.r; ++R) {
        for (let C = range.s.c; C <= range.e.c; ++C) {
          const cellRef = XLSX.utils.encode_cell({ r: R, c: C });

          if (!ws[cellRef]) ws[cellRef] = { t: 's', v: '' };

          ws[cellRef].s = {
            border: {
              top: { style: 'thin', color: { rgb: '000000' } },
              bottom: { style: 'thin', color: { rgb: '000000' } },
              left: { style: 'thin', color: { rgb: '000000' } },
              right: { style: 'thin', color: { rgb: '000000' } },
            },
            alignment: {
              vertical: 'center',
              horizontal: R <= 4 ? 'left' : 'center',
              wrapText: true,
            },
            font: {
              name: 'Calibri',
              sz: 11,
              bold: R === 0 || R === 1 || R === 7,
            },
          };
        }
      }

      // ===== EXPORT =====
      const wb = XLSX.utils.book_new();
      XLSX.utils.book_append_sheet(wb, ws, 'Asset Report');

      XLSX.writeFile(wb, 'Asset_Report.xlsx');
    });
  }

  exportPdf() {
    const payload = this.getFilterPayload(true);

    this.asset.exportPdf(payload).subscribe((res: Blob) => {
      const blob = new Blob([res], { type: 'application/pdf' });
      const url = window.URL.createObjectURL(blob);

      const a = document.createElement('a');
      a.href = url;
      a.download = 'Asset_List.pdf';
      a.click();

      window.URL.revokeObjectURL(url);
    });
  }

  goToDetails(asset: any) {
    this.router.navigate(['/home/asset-details', asset.assetId]);
  }

  onPageChange(page: number) {
    this.page = page;
    this.getAllAssetData();
  }

  trackById(index: number, item: any) {
    return item.assetId;
  }

  getUserData() {
    const userdetails = JSON.parse(
      localStorage.getItem('User_data_obj') || '{}',
    );
    if (!userdetails?.Email) return;
    this.email = userdetails.Email;
  }
}
