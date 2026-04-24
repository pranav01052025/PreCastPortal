import { Component, OnInit } from '@angular/core';
import * as XLSX from 'xlsx-js-style';
import * as FileSaver from 'file-saver';
import jsPDF from 'jspdf';
import autoTable from 'jspdf-autotable';
import { AddDefectComponent } from '../add-defect/add-defect.component';
import { MatDialog } from '@angular/material/dialog';
import Swal from 'sweetalert2';
import { DefectService } from 'src/app/services/defect.service';

@Component({
  selector: 'app-defect-list-view',
  templateUrl: './defect-list-view.component.html',
  styleUrls: ['./defect-list-view.component.css'],
})
export class DefectListViewComponent implements OnInit {
  defects: any[] = [];
  defectsData: any[] = [];
  usersList: any;

  filteredSeverityList: string[] = [];
  filteredStatusList: string[] = [];
  filteredUsersList: any[] = [];

  sortKey: any;
  sortReverse: boolean = false;
  page: number = 1;
  pageSize: number = 5;
  constructor(
    private defectService: DefectService,
    private dialog: MatDialog,
  ) {}

  ngOnInit() {
    this.loadDefects();
    this.loadUsers();
  }

  loadUsers() {
    this.defectService.getUsers().subscribe((res: any) => {
      this.usersList = res;
    });
    this.filteredSeverityList = this.severityList;
    this.filteredStatusList = this.statusList;
  }

  loadDefects() {
    this.defectService.getDefects().subscribe((res: any) => {
      this.defects = res;
      this.defectsData = res; // backup
    });
  }

  // ================= GLOBAL SEARCH (UPDATED - SAFE MASTER FILTER) =================
  searchText: string = '';

  filterDefect(event: any) {
    this.searchText = event.target.value.toLowerCase();
    this.applyFilters();
  }

  // ================= ADVANCED FILTER VARIABLES =================
  isAdvancedSearchOpen: boolean = true;
  SelectedProject: string = '';
  SelectedSeverity: string = '';
  SelectedStatus: string = '';
  SelectedUser: string = '';

  toggleAdvancedSearch() {
    this.isAdvancedSearchOpen = !this.isAdvancedSearchOpen;
  }
  openDefectFromProject(defect: any) {
    console.log(defect);
    const dialogRef = this.dialog.open(AddDefectComponent, {
      width: '600px',
      data: defect,
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        this.loadDefects();
      }
    });
  }

  filterUsersList(value: string) {
    const filterValue = (value || '').toLowerCase();

    if (!this.usersList) return;

    this.filteredUsersList = this.usersList.filter((user: any) =>
      user.fullName?.toLowerCase().includes(filterValue),
    );
  }

  // ================= MASTER FILTER ENGINE =================
  applyFilters() {
    this.defects = this.defectsData.filter((item: any) => {
      const matchSearch =
        !this.searchText ||
        item.defectTitle?.toLowerCase().includes(this.searchText) ||
        item.defectDescription?.toLowerCase().includes(this.searchText) ||
        item.assignedTo?.toLowerCase().includes(this.searchText);

      const matchProject =
        !this.SelectedProject ||
        item.projectName
          ?.toLowerCase()
          .includes(this.SelectedProject.toLowerCase());

      const matchSeverity =
        !this.SelectedSeverity || item.severity === this.SelectedSeverity;

      const matchStatus =
        !this.SelectedStatus || item.status === this.SelectedStatus;

      const matchUser =
        !this.SelectedUser || item.assignedTo === this.SelectedUser;

      return (
        matchSearch && matchProject && matchSeverity && matchStatus && matchUser
      );
    });
  }

  filterSeverity(value: string) {
    const filterValue = (value || '').toLowerCase();

    this.filteredSeverityList = this.severityList.filter((s) =>
      s.toLowerCase().includes(filterValue),
    );
  }

  filterStatus(value: string) {
    const filterValue = (value || '').toLowerCase();

    this.filteredStatusList = this.statusList.filter((s) =>
      s.toLowerCase().includes(filterValue),
    );
  }

  // ================= RESET FILTER =================
  resetFilters() {
    this.searchText = '';
    this.SelectedProject = '';
    this.SelectedSeverity = '';
    this.SelectedStatus = '';
    this.SelectedUser = '';

    this.defects = this.defectsData;
  }

  // ================= SORT (YOUR EXISTING - KEPT SAME) =================
  sort(property: string) {
    this.sortKey = property;
    this.sortReverse = !this.sortReverse;

    this.defects.sort((a, b) => {
      if (a[property] < b[property]) {
        return this.sortReverse ? 1 : -1;
      } else if (a[property] > b[property]) {
        return this.sortReverse ? -1 : 1;
      } else {
        return 0;
      }
    });
  }

  assign(defectId: string) {
    const assignedTo = prompt('Enter user name');
    if (!assignedTo) return;

    this.defectService
      .assignDefect({
        defectId,
        assignedTo,
      })
      .subscribe(() => this.loadDefects());
  }

  close(defectId: string) {
    this.defectService
      .closeDefect({ defectId })
      .subscribe(() => this.loadDefects());
  }

  selectedDefect: any = null;

  // editDefect(defect: any) {
  //   const dialogRef = this.dialog.open(AddDefectComponent, {
  //     width: '600px',
  //     data: defect
  //   });

  //   dialogRef.afterClosed().subscribe(result => {
  //     if (result) {
  //       this.loadDefects();
  //     }
  //   });
  // }

  confirmDelete(defect: any) {
    Swal.fire({
      title: 'Are you sure?',
      text: `Do you want to delete "${defect.defectTitle}"?`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#d33',
      cancelButtonColor: '#6c757d',
      confirmButtonText: 'Yes, delete it!',
      cancelButtonText: 'Cancel',
    }).then((result) => {
      if (result.isConfirmed) {
        const payload = {
          defectId: defect.id,
          deletedBy: 'Admin',
        };

        this.defectService.deleteDefect(payload).subscribe({
          next: () => {
            this.showToast('Deleted successfully', 'success');
            this.loadDefects();
          },
          error: (err: Error) => {
            console.error(err);
            this.showToast('Delete failed', 'error');
          },
        });
      }
    });
  }

  showToast(message: string, icon: 'success' | 'error' | 'warning' | 'info') {
    const Toast = Swal.mixin({
      toast: true,
      position: 'top-end',
      showConfirmButton: false,
      timer: 2500,
      timerProgressBar: true,
    });

    Toast.fire({
      icon: icon,
      title: message,
    });
  }

  getSeverityClass(severity: string): string {
    switch (severity?.toLowerCase()) {
      case 'low':
        return 'bg-success';
      case 'medium':
        return 'bg-warning';
      case 'high':
        return 'bg-danger';
      case 'critical':
        return 'bg-dark';
      default:
        return 'bg-primary';
    }
  }

  getStatusClass(status: string): string {
    switch (status?.toLowerCase()) {
      case 'open':
        return 'bg-danger';
      case 'in progress':
        return 'bg-warning text-dark';
      case 'closed':
        return 'bg-success';
      case 'pending':
        return 'bg-info text-dark';
      default:
        return 'bg-secondary';
    }
  }

  exportExcel() {
    const exportData = this.defects.map((d) => ({
      'Defect Title': d.defectTitle,
      'Project Name': d.projectName,
      Severity: d.severity,
      Status: d.status,
      'Assigned To': d.assignedTo,
    }));

    const worksheet: XLSX.WorkSheet = XLSX.utils.json_to_sheet(exportData);

    const range = XLSX.utils.decode_range(worksheet['!ref'] || '');

    for (let col = range.s.c; col <= range.e.c; col++) {
      const cellAddress = XLSX.utils.encode_cell({ r: 0, c: col }); // header row = 0

      if (worksheet[cellAddress]) {
        worksheet[cellAddress].s = {
          font: { bold: true },
        };
      }
    }

    const wscols = Object.keys(exportData[0] || {}).map((key) => ({
      wch: key.length + 5,
    }));
    worksheet['!cols'] = wscols;

    const workbook: XLSX.WorkBook = {
      Sheets: { Defects: worksheet },
      SheetNames: ['Defects'],
    };

    const excelBuffer: any = XLSX.write(workbook, {
      bookType: 'xlsx',
      type: 'array',
    });

    this.saveAsExcelFile(excelBuffer, 'Defect_List');
  }

  saveAsExcelFile(buffer: any, fileName: string): void {
    const data: Blob = new Blob([buffer], {
      type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;charset=UTF-8',
    });

    FileSaver.saveAs(data, `${fileName}_${new Date().getTime()}.xlsx`);
  }

  exportPdf() {
    const doc = new jsPDF();

    doc.setFontSize(16);
    doc.text('Defect List', 14, 15);

    const tableData = this.defects.map((d) => [
      d.defectTitle,
      d.projectName,
      d.severity,
      d.status,
      d.assignedTo || '-',
    ]);

    const headers = [
      ['Defect Title', 'Project Name', 'Severity', 'Status', 'Assigned To'],
    ];

    autoTable(doc, {
      head: headers,
      body: tableData,
      startY: 25,

      styles: {
        fontSize: 10,
      },

      headStyles: {
        fillColor: [0, 0, 0], // black
        textColor: [255, 255, 255], // white
        fontStyle: 'bold',
      },
    });

    doc.save(`Defect_List_${new Date().getTime()}.pdf`);
  }

  cancelEdit() {
    this.selectedDefect = null;
  }

  severityList = ['Low', 'Medium', 'High'];
  statusList = ['Open', 'In Progress', 'Closed'];

  openCreateDefectModal() {
    const dialogRef = this.dialog.open(AddDefectComponent, {
      width: '800px',
      maxHeight: '90vh',
      disableClose: true,
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        this.loadDefects();
      }
    });
  }
  //   filterUsers(value: string): any[] {
  //   const filterValue = (value || '').toLowerCase();

  //   if (!this.usersList) return [];

  //   return this.usersList.filter((user: any) =>
  //     user.fullName?.toLowerCase().includes(filterValue)
  //   );
  // }
}
