import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { AlertsService } from 'src/app/services/alerts.service';
import { UserService } from 'src/app/services/user.service';
import { ProjectService } from 'src/app/services/project.service';
import { CreateChecklistComponent } from '../create-checklist/create-checklist.component';

import { EditchecklistComponent } from '../edit-checklist/edit-checklist.component';
import { CreateQuestionComponent } from '../create-question/create-question.component';
import { EditQuestionComponent } from '../edit-question/edit-question.component';
import * as XLSX from 'xlsx-js-style';
import jsPDF from 'jspdf';
import autoTable from 'jspdf-autotable';
import { CreateCategoryComponent } from '../create-category/create-category.component';
import { ChecklistService } from 'src/app/services/checklist.service';
@Component({
  selector: 'app-checklist',
  templateUrl: './checklist.component.html',
  styleUrls: ['./checklist.component.css'],
})
export class ChecklistComponent implements OnInit {
  allChecklists: any[] = [];
  filteredChecklists: any[] = [];
  projectList: any[] = [];

  selectedChecklistName: string = '';
  selectedQuestionName: string = '';
  selectedProjectName: string = '';
  selectedDate: string = '';

  sortKey: string = '';
  sortReverse: boolean = false;

  currentPage: number = 1;
  itemsPerPage: number = 10;
  totalRecords: number = 0;

  expandedChecklists: { [checklistId: string]: boolean } = {};

  email: any;
  userRole: any;
  loginUserId: any;
  selectedChecklistIds: Set<string> = new Set();
  allCategories: any[] = [];
  constructor(
    private router: Router,
    private dialog: MatDialog,
    private checklistService: ChecklistService,
    private projectService: ProjectService,
    private userService: UserService,
    private alert: AlertsService,
  ) {}

  ngOnInit(): void {
    const userdetails = JSON.parse(
      localStorage.getItem('User_data_obj') || '{}',
    );
    this.email = userdetails.Email;

    this.userService.GetUserByEmail(this.email).subscribe((res) => {
      this.userRole = res[0].userRole;
      this.loginUserId = res[0].userId;

      this.projectService
        .GetProjectsByUser(this.loginUserId)
        .subscribe((projects) => {
          this.projectList = projects;
          this.loadChecklists();
        });
    });
    this.checklistService.getChecklistCategory().subscribe({
      next: (cats) => {
        this.allCategories = cats;
      },
      error: () => {},
    });
  }

  // loadChecklists(): void {
  //   this.checklistService.getAllChecklistsByUserId(this.loginUserId).subscribe({
  //     next: (data) => {
  //       this.allChecklists = data.map((c: any) => ({
  //         ...c,
  //         projectName:
  //           this.projectList.find((p: any) => p.projectId === c.projectId)
  //             ?.projectName || '-',
  //         createdDate: c.createdAt,
  //         createdBy: c.createdByName,
  //       }));
  //       this.filteredChecklists = [...this.allChecklists];
  //       this.totalRecords = this.filteredChecklists.length;
  //     },
  //     error: () => this.alert.errorAlertWrongCall(),
  //   });
  // }

  loadChecklists(): void {
    const role = localStorage.getItem('role');

    const apiCall =
      role === 'Admin'
        ? this.checklistService.getAllChecklistsForAdmin()
        : this.checklistService.getAllChecklistsByUserId(this.loginUserId);

    apiCall.subscribe({
      next: (data) => {
        this.allChecklists = data.map((c: any) => ({
          ...c,
          projectName:
            this.projectList.find((p: any) => p.projectId === c.projectId)
              ?.projectName || '-',
          createdDate: c.createdAt,
          createdBy: c.createdByName,
        }));
        this.filteredChecklists = [...this.allChecklists];
        this.totalRecords = this.filteredChecklists.length;
      },
      error: () => this.alert.errorAlertWrongCall(),
    });
  }
  toggleExpand(checklist: any): void {
    const id = checklist.checklistId;
    this.expandedChecklists[id] = !this.expandedChecklists[id];
  }

  getFilteredQuestions(checklist: any): any[] {
    const items: any[] = checklist.items || [];
    if (!this.selectedQuestionName.trim()) return items;
    return items.filter((q) =>
      q.question
        ?.toLowerCase()
        .includes(this.selectedQuestionName.toLowerCase()),
    );
  }

  applyFilters(): void {
    this.filteredChecklists = this.allChecklists.filter((c) => {
      const matchName = this.selectedChecklistName
        ? c.checklistName
            ?.toLowerCase()
            .includes(this.selectedChecklistName.toLowerCase())
        : true;
      const matchProject = this.selectedProjectName
        ? c.projectName
            ?.toLowerCase()
            .includes(this.selectedProjectName.toLowerCase())
        : true;
      const matchDate = this.selectedDate
        ? new Date(c.createdDate).toDateString() ===
          new Date(this.selectedDate).toDateString()
        : true;

      const matchQuestion = this.selectedQuestionName
        ? (c.items || []).some((q: any) =>
            q.question
              ?.toLowerCase()
              .includes(this.selectedQuestionName.toLowerCase()),
          )
        : true;

      return matchName && matchProject && matchDate && matchQuestion;
    });

    if (this.selectedQuestionName.trim()) {
      this.filteredChecklists.forEach((c) => {
        this.expandedChecklists[c.checklistId] = true;
      });
    }

    this.totalRecords = this.filteredChecklists.length;
    this.currentPage = 1;
  }

  resetFilters(): void {
    this.selectedChecklistName = '';
    this.selectedQuestionName = '';
    this.selectedProjectName = '';
    this.selectedDate = '';
    this.filteredChecklists = [...this.allChecklists];
    this.totalRecords = this.filteredChecklists.length;
    this.currentPage = 1;
  }

  sort(key: string): void {
    if (this.sortKey === key) {
      this.sortReverse = !this.sortReverse;
    } else {
      this.sortKey = key;
      this.sortReverse = false;
    }
    this.filteredChecklists.sort((a, b) => {
      const valA = a[key] ?? '';
      const valB = b[key] ?? '';
      const cmp = valA < valB ? -1 : valA > valB ? 1 : 0;
      return this.sortReverse ? -cmp : cmp;
    });
  }

  loadPaginationData(page: number): void {
    this.currentPage = page;
  }

  goToChecklistDetails(checklist: any): void {
    const dialogConfig: MatDialogConfig = {
      width: '31%',
      data: {
        checklistId: checklist.checklistId || checklist.ChecklistId,
        checklistData: checklist,
      },
    };
    const dialogRef = this.dialog.open(EditchecklistComponent, dialogConfig);
    dialogRef
      .afterClosed()
      .subscribe(() => setTimeout(() => this.loadChecklists(), 1000));
  }

  openCreateChecklistDialog(): void {
    const dialogConfig: MatDialogConfig = { width: '31%', data: {} };
    const dialogRef = this.dialog.open(CreateChecklistComponent, dialogConfig);
    dialogRef
      .afterClosed()
      .subscribe(() => setTimeout(() => this.loadChecklists(), 1000));
  }

  openCreateQuestionDialog(): void {
    const dialogConfig: MatDialogConfig = { width: '31%', data: {} };
    const dialogRef = this.dialog.open(CreateQuestionComponent, dialogConfig);
    dialogRef
      .afterClosed()
      .subscribe(() => setTimeout(() => this.loadChecklists(), 1000));
  }
  openCreateCategoryDialog(): void {
    const dialogConfig: MatDialogConfig = { width: '31%', data: {} };
    const dialogRef = this.dialog.open(CreateCategoryComponent, dialogConfig);
    dialogRef
      .afterClosed()
      .subscribe(() => setTimeout(() => this.loadChecklists(), 1000));
  }

  openEditQuestionDialog(question: any): void {
    const dialogConfig: MatDialogConfig = {
      width: '31%',
      data: {
        checklistId: question.checklistItemId || question.checklistId,
        checklistData: question,
      },
    };
    const dialogRef = this.dialog.open(EditQuestionComponent, dialogConfig);
    dialogRef
      .afterClosed()
      .subscribe(() => setTimeout(() => this.loadChecklists(), 1000));
  }

  toggleChecklistSelection(checklistId: string, event: any): void {
    if (event.target.checked) {
      this.selectedChecklistIds.add(checklistId);
    } else {
      this.selectedChecklistIds.delete(checklistId);
    }
  }

  toggleSelectAll(event: any): void {
    if (event.target.checked) {
      this.filteredChecklists.forEach((c) =>
        this.selectedChecklistIds.add(c.checklistId),
      );
    } else {
      this.selectedChecklistIds.clear();
    }
  }

  isAllSelected(): boolean {
    return (
      this.filteredChecklists.length > 0 &&
      this.filteredChecklists.every((c) =>
        this.selectedChecklistIds.has(c.checklistId),
      )
    );
  }

  // exportToExcel(): void {
  //   const selectedChecklists = this.filteredChecklists.filter(c =>
  //     this.selectedChecklistIds.has(c.checklistId)
  //   );

  //   selectedChecklists.forEach(checklist => {
  //     const wb = XLSX.utils.book_new();
  //     const wsData: any[][] = [];

  //     wsData.push(['', '', '', 'Inspection Record', '', '', '', '', '', '', '', '', '']);

  //     wsData.push(['', '', '', checklist.projectName || '-', '', '', '', '', '', '', '', '', '']);

  //     wsData.push(['', '', '', '', '', '', '', '', '', '', '', '', '']);

  //     wsData.push(['Checklist No.:', checklist.checklistId || '-', '', '', '', '', '', 'Checklist Name:', checklist.checklistName || '-', '', '', '', '']);

  //     wsData.push(['Inspector Name:', '', '', 'Date.:', '', '', '', 'Lot No.', '', '', '', '', '']);

  //     wsData.push(['Shift:', '', '', 'Lot Qty:', '', '', '', '', '', '', '', '', '']);

  //     wsData.push([null, null, null, null, null, null, null, null, null, null, null, null, null]);

  //     wsData.push([null, null, null, null, null, null, null, null, null, null, null, null, null]);

  //     wsData.push([
  //       'Sr. No.', 'Parameter', 'Specifications', 'Evaluation Method',
  //       'FPA', '', '',
  //       'In-process inspection after 4 hours of Last Inspection', '', '',
  //       'LPA', '', ''
  //     ]);

  //     wsData.push([
  //       '', '', '', '',
  //       'Time', '', '',
  //       'Time', '', '',
  //       'Time', '', ''
  //     ]);
  //     const items: any[] = checklist.items || [];
  //     if (items.length === 0) {
  //       wsData.push(['', 'No questions found.', '', '', '', '', '', '', '', '', '', '', '']);
  //     } else {
  //       items.forEach((item: any, idx: number) => {
  //         wsData.push([
  //           idx + 1,
  //           item.question || '-',
  //           this.formatSpecification(item),
  //           item.evaluationMethod || '-',
  //           '', '', '',
  //           '', '', '',
  //           '', '', ''
  //         ]);
  //       });
  //     }

  //     wsData.push(['', '', '', '', '', '', '', '', '', '', '', '', '']);
  //     wsData.push(['', '', '', '', '', '', '', '', '', '', '', '', '']);

  //     wsData.push(['', 'Prepared By', '', '', '', '', '', '', '', '', '', 'Checked By', '']);
  //     wsData.push(['', 'QC Inspector', '', '', '', '', '', '', '', '', '', 'QA Engineer', '']);

  //     const ws: any = XLSX.utils.aoa_to_sheet(wsData);

  //     ws['!merges'] = [

  //       { s: { r: 0, c: 3 }, e: { r: 0, c: 9 } },

  //       { s: { r: 1, c: 3 }, e: { r: 1, c: 9 } },

  //       { s: { r: 3, c: 1 }, e: { r: 3, c: 6 } },

  //       { s: { r: 3, c: 8 }, e: { r: 3, c: 12 } },

  //       { s: { r: 4, c: 1 }, e: { r: 4, c: 2 } },

  //       { s: { r: 4, c: 4 }, e: { r: 4, c: 6 } },

  //       { s: { r: 4, c: 8 }, e: { r: 4, c: 12 } },

  //       { s: { r: 5, c: 1 }, e: { r: 5, c: 2 } },

  //       { s: { r: 5, c: 4 }, e: { r: 5, c: 6 } },

  //       { s: { r: 8, c: 0 }, e: { r: 9, c: 0 } },

  //       { s: { r: 8, c: 1 }, e: { r: 9, c: 1 } },

  //       { s: { r: 8, c: 2 }, e: { r: 9, c: 2 } },

  //       { s: { r: 8, c: 3 }, e: { r: 9, c: 3 } },

  //       { s: { r: 8, c: 4 }, e: { r: 8, c: 6 } },
  //       { s: { r: 9, c: 4 }, e: { r: 9, c: 6 } },

  //       { s: { r: 8, c: 7 }, e: { r: 8, c: 9 } },
  //       { s: { r: 9, c: 7 }, e: { r: 9, c: 9 } },

  //       { s: { r: 8, c: 10 }, e: { r: 8, c: 12 } },
  //       { s: { r: 9, c: 10 }, e: { r: 9, c: 12 } },
  //     ];

  //     ws['!cols'] = [
  //       { wch: 10 },
  //       { wch: 28 },
  //       { wch: 20 },
  //       { wch: 22 },
  //       { wch: 12 },
  //       { wch: 12 },
  //       { wch: 12 },
  //       { wch: 22 },
  //       { wch: 18 },
  //       { wch: 18 },
  //       { wch: 12 },
  //       { wch: 14 },
  //       { wch: 14 },
  //     ];

  //     const totalRows = wsData.length;
  //     const totalCols = 13;

  // const BLANK_ROWS    = [6, 7, totalRows - 4, totalRows - 3];
  //     const HEADER_ROWS   = [3, 4, 5];
  //     const COL_HDR_ROWS  = [8, 9];
  //     const DATA_ROW_START = 10;
  //     const DATA_ROW_END   = totalRows - 3;
  //     const FOOTER_ROWS   = [totalRows - 2, totalRows - 1];

  //     const thinBorder = {
  //       top:    { style: 'thin',   color: { rgb: '000000' } },
  //       bottom: { style: 'thin',   color: { rgb: '000000' } },
  //       left:   { style: 'thin',   color: { rgb: '000000' } },
  //       right:  { style: 'thin',   color: { rgb: '000000' } },
  //     };

  //     const thickBorder = {
  //       top:    { style: 'medium', color: { rgb: '000000' } },
  //       bottom: { style: 'medium', color: { rgb: '000000' } },
  //       left:   { style: 'medium', color: { rgb: '000000' } },
  //       right:  { style: 'medium', color: { rgb: '000000' } },
  //     };

  //     const centerAlign = { horizontal: 'center', vertical: 'center', wrapText: true };
  //     const leftAlign   = { horizontal: 'left',   vertical: 'center', wrapText: true };

  //     const outerTop    = 0;
  //     const outerBottom = totalRows - 1;
  //     const outerLeft   = 0;
  //     const outerRight  = 12;

  //     for (let r = 0; r < totalRows; r++) {
  //       for (let c = 0; c < totalCols; c++) {
  //         const cellAddr = XLSX.utils.encode_cell({ r, c });

  //         if (BLANK_ROWS.includes(r)) continue;

  //         if (!ws[cellAddr]) {
  //           ws[cellAddr] = { t: 's', v: '' };
  //         }

  //         const style: any = {
  //           font: { name: 'Arial', sz: 10 },
  //           alignment: leftAlign,
  //         };

  //         const needsBorder =
  //           HEADER_ROWS.includes(r) ||
  //           COL_HDR_ROWS.includes(r) ||
  //           (r >= DATA_ROW_START && r <= DATA_ROW_END) ||
  //           FOOTER_ROWS.includes(r);

  //         if (needsBorder) {
  //           style.border = { ...thinBorder };
  //         }

  //         const isOuterTop    = r === outerTop;
  //         const isOuterBottom = r === outerBottom;
  //         const isOuterLeft   = c === outerLeft;
  //         const isOuterRight  = c === outerRight;

  //         if (needsBorder || isOuterTop || isOuterBottom) {
  //           if (!style.border) style.border = {};

  //           if (isOuterTop)    style.border.top    = thickBorder.top;
  //           if (isOuterBottom) style.border.bottom = thickBorder.bottom;
  //           if (isOuterLeft)   style.border.left   = thickBorder.left;
  //           if (isOuterRight)  style.border.right  = thickBorder.right;
  //         }

  //         if (r === 0) {
  //           style.font = { name: 'Arial', sz: 14, bold: true };
  //           style.alignment = centerAlign;
  //         }

  //         if (r === 1) {
  //           style.font = { name: 'Arial', sz: 12, bold: true };
  //           style.alignment = centerAlign;
  //         }

  //         if (HEADER_ROWS.includes(r) && (c === 0 || c === 3 || c === 7)) {
  //           style.font = { name: 'Arial', sz: 10, bold: true };
  //         }

  //         if (COL_HDR_ROWS.includes(r)) {
  //           style.font      = { name: 'Arial', sz: 10, bold: true };
  //           style.alignment = centerAlign;
  //         }

  //         if (r >= DATA_ROW_START && r <= DATA_ROW_END) {
  //           style.alignment = centerAlign;
  //           if (c === 1 || c === 3) {
  //             style.alignment = leftAlign;
  //           }
  //         }

  //         if (FOOTER_ROWS.includes(r)) {
  //           style.font      = { name: 'Arial', sz: 10, bold: true };
  //           style.alignment = centerAlign;
  //         }

  //         ws[cellAddr].s = style;
  //       }
  //     }

  //     for (let r = 0; r < totalRows; r++) {
  //       for (let c = 0; c < totalCols; c++) {
  //         const cellAddr = XLSX.utils.encode_cell({ r, c });
  //         const isOuterLeft   = c === outerLeft;
  //         const isOuterRight  = c === outerRight;
  //         const isOuterTop    = r === outerTop;
  //         const isOuterBottom = r === outerBottom;

  //         if (isOuterLeft || isOuterRight || isOuterTop || isOuterBottom) {
  //           if (!ws[cellAddr]) ws[cellAddr] = { t: 's', v: '' };
  //           if (!ws[cellAddr].s) ws[cellAddr].s = { font: { name: 'Arial', sz: 10 } };
  //           if (!ws[cellAddr].s.border) ws[cellAddr].s.border = {};

  //           if (isOuterTop)    ws[cellAddr].s.border.top    = { style: 'medium', color: { rgb: '000000' } };
  //           if (isOuterBottom) ws[cellAddr].s.border.bottom = { style: 'medium', color: { rgb: '000000' } };
  //           if (isOuterLeft)   ws[cellAddr].s.border.left   = { style: 'medium', color: { rgb: '000000' } };
  //           if (isOuterRight)  ws[cellAddr].s.border.right  = { style: 'medium', color: { rgb: '000000' } };
  //         }
  //       }
  //     }

  //     const safeSheetName = (checklist.checklistName || 'Checklist').slice(0, 31);
  //     XLSX.utils.book_append_sheet(wb, ws, safeSheetName);

  //     const fileName = `${checklist.checklistName || 'Checklist'}_${new Date().toISOString().slice(0, 10)}.xlsx`;
  //     XLSX.writeFile(wb, fileName);
  //   });
  // }

  exportToExcel(): void {
    const selectedChecklists = this.filteredChecklists.filter((c) =>
      this.selectedChecklistIds.has(c.checklistId),
    );

    selectedChecklists.forEach((checklist) => {
      const wb = XLSX.utils.book_new();
      const wsData: any[][] = [];

      wsData.push([
        '',
        '',
        '',
        'Inspection Record',
        '',
        '',
        '',
        '',
        '',
        '',
        '',
        '',
        '',
      ]);
      wsData.push([
        '',
        '',
        '',
        checklist.projectName || '-',
        '',
        '',
        '',
        '',
        '',
        '',
        '',
        '',
        '',
      ]);
      wsData.push(['', '', '', '', '', '', '', '', '', '', '', '', '']);

      wsData.push([
        'Checklist No.:',
        checklist.checklistId || '-',
        '',
        '',
        '',
        '',
        '',
        'Checklist Name:',
        checklist.checklistName || '-',
        '',
        '',
        '',
        '',
      ]);
      wsData.push([
        'Inspector Name:',
        '',
        '',
        'Date.:',
        '',
        '',
        '',
        'Lot No.',
        '',
        '',
        '',
        '',
        '',
      ]);
      wsData.push([
        'Shift:',
        '',
        '',
        'Lot Qty:',
        '',
        '',
        '',
        '',
        '',
        '',
        '',
        '',
        '',
      ]);

      wsData.push([
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null,
      ]);
      wsData.push([
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null,
      ]);

      wsData.push([
        'Sr. No.',
        'Parameter',
        'Specifications',
        'Evaluation Method',
        'FPA',
        '',
        '',
        'In-process inspection after 4 hours of Last Inspection',
        '',
        '',
        'LPA',
        '',
        '',
      ]);

      wsData.push([
        '',
        '',
        '',
        '',
        'Time',
        '',
        '',
        'Time',
        '',
        '',
        'Time',
        '',
        '',
      ]);

      const items: any[] = checklist.items || [];

      const categoryRowIndexes: number[] = [];

      if (items.length === 0) {
        wsData.push([
          '',
          'No questions found.',
          '',
          '',
          '',
          '',
          '',
          '',
          '',
          '',
          '',
          '',
          '',
        ]);
      } else {
        const grouped: any = {};
        items.forEach((item) => {
          const category = item.categoryName || 'General';
          if (!grouped[category]) grouped[category] = [];
          grouped[category].push(item);
        });

        let srNo = 1;

        Object.keys(grouped).forEach((category) => {
          categoryRowIndexes.push(wsData.length);

          wsData.push([
            '',
            category,
            '',
            '',
            '',
            '',
            '',
            '',
            '',
            '',
            '',
            '',
            '',
          ]);

          grouped[category].forEach((item: any) => {
            wsData.push([
              srNo++,
              item.question || '-',
              this.formatSpecification(item),
              item.evaluationMethod || '-',
              '',
              '',
              '',
              '',
              '',
              '',
              '',
              '',
              '',
            ]);
          });
        });
      }

      wsData.push(['', '', '', '', '', '', '', '', '', '', '', '', '']);
      wsData.push(['', '', '', '', '', '', '', '', '', '', '', '', '']);

      wsData.push([
        '',
        'Prepared By',
        '',
        '',
        '',
        '',
        '',
        '',
        '',
        '',
        '',
        'Checked By',
        '',
      ]);
      wsData.push([
        '',
        'QC Inspector',
        '',
        '',
        '',
        '',
        '',
        '',
        '',
        '',
        '',
        'QA Engineer',
        '',
      ]);

      const ws: any = XLSX.utils.aoa_to_sheet(wsData);

      ws['!merges'] = [
        { s: { r: 0, c: 3 }, e: { r: 0, c: 9 } },
        { s: { r: 1, c: 3 }, e: { r: 1, c: 9 } },

        { s: { r: 3, c: 1 }, e: { r: 3, c: 6 } },
        { s: { r: 3, c: 8 }, e: { r: 3, c: 12 } },

        { s: { r: 4, c: 1 }, e: { r: 4, c: 2 } },
        { s: { r: 4, c: 4 }, e: { r: 4, c: 6 } },
        { s: { r: 4, c: 8 }, e: { r: 4, c: 12 } },

        { s: { r: 5, c: 1 }, e: { r: 5, c: 2 } },
        { s: { r: 5, c: 4 }, e: { r: 5, c: 6 } },

        { s: { r: 8, c: 0 }, e: { r: 9, c: 0 } },
        { s: { r: 8, c: 1 }, e: { r: 9, c: 1 } },
        { s: { r: 8, c: 2 }, e: { r: 9, c: 2 } },
        { s: { r: 8, c: 3 }, e: { r: 9, c: 3 } },

        { s: { r: 8, c: 4 }, e: { r: 8, c: 6 } },
        { s: { r: 9, c: 4 }, e: { r: 9, c: 6 } },

        { s: { r: 8, c: 7 }, e: { r: 8, c: 9 } },
        { s: { r: 9, c: 7 }, e: { r: 9, c: 9 } },

        { s: { r: 8, c: 10 }, e: { r: 8, c: 12 } },
        { s: { r: 9, c: 10 }, e: { r: 9, c: 12 } },
      ];

      ws['!cols'] = [
        { wch: 10 },
        { wch: 28 },
        { wch: 20 },
        { wch: 22 },
        { wch: 12 },
        { wch: 12 },
        { wch: 12 },
        { wch: 22 },
        { wch: 18 },
        { wch: 18 },
        { wch: 12 },
        { wch: 14 },
        { wch: 14 },
      ];

      const totalRows = wsData.length;
      const totalCols = 13;

      const BLANK_ROWS = [6, 7, totalRows - 4, totalRows - 3];
      const HEADER_ROWS = [3, 4, 5];
      const COL_HDR_ROWS = [8, 9];
      const DATA_ROW_START = 10;
      const DATA_ROW_END = totalRows - 3;
      const FOOTER_ROWS = [totalRows - 2, totalRows - 1];

      const thinBorder = {
        top: { style: 'thin', color: { rgb: '000000' } },
        bottom: { style: 'thin', color: { rgb: '000000' } },
        left: { style: 'thin', color: { rgb: '000000' } },
        right: { style: 'thin', color: { rgb: '000000' } },
      };

      const centerAlign = {
        horizontal: 'center',
        vertical: 'center',
        wrapText: true,
      };
      const leftAlign = {
        horizontal: 'left',
        vertical: 'center',
        wrapText: true,
      };

      for (let r = 0; r < totalRows; r++) {
        for (let c = 0; c < totalCols; c++) {
          const cellAddr = XLSX.utils.encode_cell({ r, c });

          if (BLANK_ROWS.includes(r)) continue;
          if (!ws[cellAddr]) ws[cellAddr] = { t: 's', v: '' };

          const style: any = {
            font: { name: 'Arial', sz: 10 },
            alignment: leftAlign,
          };

          if (categoryRowIndexes.includes(r)) {
            style.font = { name: 'Arial', sz: 10, bold: true };
            style.alignment = leftAlign;
          }

          if (
            HEADER_ROWS.includes(r) ||
            COL_HDR_ROWS.includes(r) ||
            (r >= DATA_ROW_START && r <= DATA_ROW_END) ||
            FOOTER_ROWS.includes(r)
          ) {
            style.border = thinBorder;
          }

          if (COL_HDR_ROWS.includes(r)) {
            style.font = { name: 'Arial', sz: 10, bold: true };
            style.alignment = centerAlign;
          }

          if (r >= DATA_ROW_START && r <= DATA_ROW_END) {
            style.alignment = centerAlign;
            if (c === 1 || c === 3) style.alignment = leftAlign;
          }

          ws[cellAddr].s = style;
        }
      }

      const safeSheetName = (checklist.checklistName || 'Checklist').slice(
        0,
        31,
      );
      XLSX.utils.book_append_sheet(wb, ws, safeSheetName);

      const fileName = `${checklist.checklistName || 'Checklist'}_${new Date().toISOString().slice(0, 10)}.xlsx`;
      XLSX.writeFile(wb, fileName);
    });
  }

  private formatSpecification(item: any): string {
    if (!item.specificationType) return item.value || '-';
    switch (item.specificationType) {
      case 'textbox':
        return item.value || '-';
      case 'yesno':
        return item.yesNo === true ? 'Yes' : item.yesNo === false ? 'No' : '-';
      case 'fromto':
        return `${item.fromValue ?? '-'} – ${item.toValue ?? '-'}`;
      default:
        return item.value || '-';
    }
  }

  // exportToPdf(): void {
  //   const selectedChecklists = this.filteredChecklists.filter((c) =>
  //     this.selectedChecklistIds.has(c.checklistId),
  //   );

  //   selectedChecklists.forEach((checklist) => {
  //     const doc = new jsPDF({
  //       orientation: 'landscape',
  //       unit: 'mm',
  //       format: 'a4',
  //     });
  //     const pageW = doc.internal.pageSize.getWidth();
  //     const pageH = doc.internal.pageSize.getHeight();
  //     const marginX = 5;
  //     const marginTop = 5;
  //     const marginBottom = 5;
  //     let y = 12;

  //     doc.setFontSize(14);
  //     doc.setFont('helvetica', 'bold');
  //     doc.text('Inspection Record', pageW / 2, y, { align: 'center' });
  //     y += 6;

  //     doc.setFontSize(11);
  //     doc.text(checklist.projectName || '-', pageW / 2, y, { align: 'center' });
  //     y += 8;

  //     doc.setFontSize(9);
  //     doc.setFont('helvetica', 'bold');
  //     doc.text('Checklist No. :', 10, y);
  //     doc.setFont('helvetica', 'normal');
  //     doc.text(checklist.checklistId || '-', 28, y);

  //     doc.setFont('helvetica', 'bold');
  //     doc.text('Checklist Name :', pageW / 2, y);
  //     doc.setFont('helvetica', 'normal');
  //     doc.text(checklist.checklistName || '-', pageW / 2 + 24, y);
  //     y += 6;

  //     doc.setFont('helvetica', 'bold');
  //     doc.text('Inspector Name :', 10, y);
  //     doc.setFont('helvetica', 'bold');
  //     doc.text('Date. :', 90, y);
  //     doc.setFont('helvetica', 'bold');
  //     doc.text('Lot No. :', pageW / 2, y);
  //     y += 6;

  //     doc.setFont('helvetica', 'bold');
  //     doc.text('Shift :', 10, y);
  //     doc.setFont('helvetica', 'bold');
  //     doc.text('Lot Qty :', 90, y);
  //     y += 8;

  //     const items = checklist.items || [];
  //     const tableRows =
  //       items.length > 0
  //         ? items.map((item: any, idx: number) => [
  //             idx + 1,
  //             item.question || '-',
  //             this.formatSpecification(item),
  //             item.evaluationMethod || '-',
  //             '',
  //             '',
  //             '',
  //             '',
  //             '',
  //             '',
  //             '',
  //             '',
  //             '',
  //           ])
  //         : [
  //             [
  //               '',
  //               'No questions found.',
  //               '',
  //               '',
  //               '',
  //               '',
  //               '',
  //               '',
  //               '',
  //               '',
  //               '',
  //               '',
  //               '',
  //             ],
  //           ];

  //     autoTable(doc, {
  //       startY: y,
  //       head: [
  //         [
  //           'Sr.\nNo.',
  //           'Parameter',
  //           'Specifications',
  //           'Evaluation Method',
  //           'FPA\nTime\n1',
  //           'FPA\nTime\n2',
  //           'FPA\nTime\n3',
  //           'In-process\nTime 1',
  //           'In-pro\ncess\nTime\n2',
  //           'In-pro\ncess\nTime\n3',
  //           'LPA\nTime\n1',
  //           'LPA\nTime\n2',
  //           'LPA\nTime\n3',
  //         ],
  //       ],
  //       body: tableRows,
  //       theme: 'grid',
  //       styles: {
  //         fontSize: 8,
  //         font: 'helvetica',
  //         cellPadding: 2,
  //         valign: 'middle',
  //         lineColor: [0, 0, 0],
  //         lineWidth: 0.1,
  //       },
  //       headStyles: {
  //         fillColor: [255, 255, 255],
  //         textColor: [0, 0, 0],
  //         fontStyle: 'bold',
  //         halign: 'center',
  //         valign: 'middle',
  //         lineColor: [0, 0, 0],
  //         lineWidth: 0.1,
  //       },
  //       columnStyles: {
  //         0: { cellWidth: 12, halign: 'center' },
  //         1: { cellWidth: 45 },
  //         2: { cellWidth: 30 },
  //         3: { cellWidth: 35 },
  //         4: { cellWidth: 12 },
  //         5: { cellWidth: 12 },
  //         6: { cellWidth: 12 },
  //         7: { cellWidth: 22 },
  //         8: { cellWidth: 12 },
  //         9: { cellWidth: 12 },
  //         10: { cellWidth: 12 },
  //         11: { cellWidth: 12 },
  //         12: { cellWidth: 12 },
  //       },

  //       didDrawPage: (data) => {
  //         const left = data.settings.margin.left ?? marginX;
  //         const right = pageW - (data.settings.margin.right ?? marginX);
  //         const top = marginTop;
  //         const bottom = pageH - marginBottom;

  //         doc.setDrawColor(0, 0, 0);
  //         doc.setLineWidth(0.5);

  //         doc.line(marginX, top, marginX, bottom);
  //         doc.line(pageW - marginX, top, pageW - marginX, bottom);
  //         doc.line(marginX, top, pageW - marginX, top);
  //         doc.line(marginX, bottom, pageW - marginX, bottom);
  //       },
  //     });

  //     const finalY = (doc as any).lastAutoTable.finalY + 12;
  //     doc.setFontSize(9);
  //     doc.setFont('helvetica', 'bold');
  //     doc.text('Prepared By', 30, finalY, { align: 'center' });
  //     doc.text('Checked By', pageW - 30, finalY, { align: 'center' });
  //     doc.setFont('helvetica', 'normal');
  //     doc.text('QC Inspector', 30, finalY + 5, { align: 'center' });
  //     doc.text('QA Engineer', pageW - 30, finalY + 5, { align: 'center' });

  //     const fileName = `${checklist.checklistName || 'Checklist'}_${new Date().toISOString().slice(0, 10)}.pdf`;
  //     doc.save(fileName);
  //   });
  // }

  exportToPdf(): void {
    const selectedChecklists = this.filteredChecklists.filter((c) =>
      this.selectedChecklistIds.has(c.checklistId),
    );

    selectedChecklists.forEach((checklist) => {
      const doc = new jsPDF({
        orientation: 'landscape',
        unit: 'mm',
        format: 'a4',
      });
      const pageW = doc.internal.pageSize.getWidth();
      const pageH = doc.internal.pageSize.getHeight();
      const marginX = 5;
      const marginTop = 5;
      const marginBottom = 5;
      let y = 12;

      doc.setFontSize(14);
      doc.setFont('helvetica', 'bold');
      doc.text('Inspection Record', pageW / 2, y, { align: 'center' });
      y += 6;

      doc.setFontSize(11);
      doc.text(checklist.projectName || '-', pageW / 2, y, { align: 'center' });
      y += 8;

      doc.setFontSize(9);
      doc.setFont('helvetica', 'bold');
      doc.text('Checklist No. :', 10, y);
      doc.setFont('helvetica', 'normal');
      doc.text(checklist.checklistId || '-', 28, y);

      doc.setFont('helvetica', 'bold');
      doc.text('Checklist Name :', pageW / 2, y);
      doc.setFont('helvetica', 'normal');
      doc.text(checklist.checklistName || '-', pageW / 2 + 24, y);
      y += 6;

      doc.setFont('helvetica', 'bold');
      doc.text('Inspector Name :', 10, y);
      doc.setFont('helvetica', 'bold');
      doc.text('Date. :', 90, y);
      doc.setFont('helvetica', 'bold');
      doc.text('Lot No. :', pageW / 2, y);
      y += 6;

      doc.setFont('helvetica', 'bold');
      doc.text('Shift :', 10, y);
      doc.setFont('helvetica', 'bold');
      doc.text('Lot Qty :', 90, y);
      y += 8;

      const items = checklist.items || [];

      const tableRows: any[] = [];

      if (items.length === 0) {
        tableRows.push([
          '',
          'No questions found.',
          '',
          '',
          '',
          '',
          '',
          '',
          '',
          '',
          '',
          '',
          '',
        ]);
      } else {
        const grouped: any = {};
        items.forEach((item: any) => {
          const category = item.categoryName || 'General';
          if (!grouped[category]) grouped[category] = [];
          grouped[category].push(item);
        });

        let srNo = 1;

        Object.keys(grouped).forEach((category) => {
          tableRows.push([
            {
              content: category,
              colSpan: 13,
              styles: {
                fontStyle: 'bold',
                halign: 'left',
                fillColor: [240, 240, 240],
                textColor: [0, 0, 0],
              },
            },
          ]);

          grouped[category].forEach((item: any) => {
            tableRows.push([
              srNo++,
              item.question || '-',
              this.formatSpecification(item),
              item.evaluationMethod || '-',
              '',
              '',
              '',
              '',
              '',
              '',
              '',
              '',
              '',
            ]);
          });
        });
      }

      autoTable(doc, {
        startY: y,
        head: [
          [
            'Sr.\nNo.',
            'Parameter',
            'Specifications',
            'Evaluation Method',
            'FPA\nTime\n1',
            'FPA\nTime\n2',
            'FPA\nTime\n3',
            'In-process\nTime 1',
            'In-pro\ncess\nTime\n2',
            'In-pro\ncess\nTime\n3',
            'LPA\nTime\n1',
            'LPA\nTime\n2',
            'LPA\nTime\n3',
          ],
        ],
        body: tableRows,
        theme: 'grid',
        styles: {
          fontSize: 8,
          font: 'helvetica',
          cellPadding: 2,
          valign: 'middle',
          lineColor: [0, 0, 0],
          lineWidth: 0.1,
        },
        headStyles: {
          fillColor: [255, 255, 255],
          textColor: [0, 0, 0],
          fontStyle: 'bold',
          halign: 'center',
          valign: 'middle',
          lineColor: [0, 0, 0],
          lineWidth: 0.1,
        },
        columnStyles: {
          0: { cellWidth: 12, halign: 'center' },
          1: { cellWidth: 45 },
          2: { cellWidth: 30 },
          3: { cellWidth: 35 },
          4: { cellWidth: 12 },
          5: { cellWidth: 12 },
          6: { cellWidth: 12 },
          7: { cellWidth: 22 },
          8: { cellWidth: 12 },
          9: { cellWidth: 12 },
          10: { cellWidth: 12 },
          11: { cellWidth: 12 },
          12: { cellWidth: 12 },
        },

        didDrawPage: (data:any) => {
          doc.setDrawColor(0, 0, 0);
          doc.setLineWidth(0.5);
          doc.line(marginX, marginTop, marginX, pageH - marginBottom);
          doc.line(
            pageW - marginX,
            marginTop,
            pageW - marginX,
            pageH - marginBottom,
          );
          doc.line(marginX, marginTop, pageW - marginX, marginTop);
          doc.line(
            marginX,
            pageH - marginBottom,
            pageW - marginX,
            pageH - marginBottom,
          );
        },
      });

      const finalY = (doc as any).lastAutoTable.finalY + 12;
      doc.setFontSize(9);
      doc.setFont('helvetica', 'bold');
      doc.text('Prepared By', 30, finalY, { align: 'center' });
      doc.text('Checked By', pageW - 30, finalY, { align: 'center' });
      doc.setFont('helvetica', 'normal');
      doc.text('QC Inspector', 30, finalY + 5, { align: 'center' });
      doc.text('QA Engineer', pageW - 30, finalY + 5, { align: 'center' });

      const fileName = `${checklist.checklistName || 'Checklist'}_${new Date().toISOString().slice(0, 10)}.pdf`;
      doc.save(fileName);
    });
  }

  deleteChecklist(checklist: any): void {
    this.alert
      .confirmDeleteAlert('Are you sure you want to delete this checklist?')
      .then((confirmed: boolean) => {
        if (!confirmed) return;
        this.checklistService.deleteChecklist(checklist.checklistId).subscribe({
          next: (res) => {
            this.alert.successAlert(
              res.message || 'Checklist deleted successfully',
            );
            this.selectedChecklistIds.delete(checklist.checklistId);
            setTimeout(() => this.loadChecklists(), 500);
          },
          error: () => this.alert.errorAlertWrongCall(),
        });
      });
  }

  deleteQuestion(question: any, event: Event): void {
    event.stopPropagation();
    this.alert
      .confirmDeleteAlert('Are you sure you want to delete this question?')
      .then((confirmed: boolean) => {
        if (!confirmed) return;
        this.checklistService
          .deleteQuestion(question.checklistItemId || question.questionId)
          .subscribe({
            next: (res) => {
              this.alert.successAlert(
                res.message || 'Question deleted successfully',
              );
              setTimeout(() => this.loadChecklists(), 500);
            },
            error: () => this.alert.errorAlertWrongCall(),
          });
      });
  }

  importFromExcel(event: any): void {
    const file = event.target.files[0];
    if (!file) return;

    const reader = new FileReader();
    reader.onload = (e: any) => {
      try {
        const workbook = XLSX.read(e.target.result, { type: 'binary' });

        workbook.SheetNames.forEach((sheetName: string) => {
          const ws = workbook.Sheets[sheetName];
          const rows: any[][] = XLSX.utils.sheet_to_json(ws, { header: 1 });

          const checklistName = sheetName.trim();
          const projectName = rows[1]?.[3] || '';

          const matchedProject = this.projectList.find(
            (p: any) =>
              p.projectName?.toLowerCase() === projectName?.toLowerCase(),
          );

          const questions: any[] = [];
          let currentCategoryId = null;

          for (let i = 10; i < rows.length; i++) {
            const row = rows[i];
            if (!row || row.every((cell: any) => !cell)) continue;

            const srNo = row[0];
            const col1 = row[1];
            const spec = row[2];
            const evalMeth = row[3];

            if (!srNo && col1 && typeof col1 === 'string' && col1.trim()) {
              const catName = col1.trim().toLowerCase();
              const matched = this.allCategories.find(
                (c: any) => c.categoryName?.toLowerCase() === catName,
              );
              currentCategoryId = matched?.categoryId ?? null;
              continue;
            }

            if (srNo && col1) {
              questions.push({
                question: String(col1).trim(),
                specification: String(spec || '').trim(),
                evaluationMethod: String(evalMeth || '').trim(),
                categoryId: currentCategoryId,
              });
            }
          }

          if (questions.length === 0) {
            this.alert.warningAlert(
              `No questions found in sheet: ${sheetName}`,
            );
            return;
          }

          const existingChecklist = this.allChecklists.find(
            (c: any) =>
              c.checklistName?.toLowerCase() === checklistName.toLowerCase(),
          );

          if (existingChecklist) {
            this.importQuestionsToChecklist(
              existingChecklist.checklistId,
              questions,
              existingChecklist.items || [],
            );
          } else {
            const payload = {
              checklistName: checklistName,
              projectId: matchedProject?.projectId || '',
              userId: this.loginUserId,
              items: [],
            };

            this.checklistService.createChecklist(payload).subscribe({
              next: (res) => {
                this.importQuestionsToChecklist(res.checklistId, questions, []);
              },
              error: () => this.alert.errorAlertWrongCall(),
            });
          }
        });
      } catch (err) {
        this.alert.errorAlertWrongCall();
      }

      event.target.value = '';
    };

    reader.readAsBinaryString(file);
  }

  importQuestionsToChecklist(
    checklistId: string,
    questions: any[],
    existingItems: any[],
  ): void {
    const existingQuestions = existingItems.map((q: any) =>
      q.question?.toLowerCase().trim(),
    );

    const newQuestions = questions.filter(
      (q) => !existingQuestions.includes(q.question.toLowerCase().trim()),
    );

    const duplicateCount = questions.length - newQuestions.length;

    if (newQuestions.length === 0) {
      this.alert.warningAlert(
        'All questions already exist in this checklist. No new questions added.',
      );
      return;
    }

    let completed = 0;

    newQuestions.forEach((q) => {
      const specType = this.getSpecificationType(q.specification);

      const payload: any = {
        question: q.question,
        specificationType: specType,
        evaluationMethod: q.evaluationMethod || null,
        checklistIds: [checklistId],
      };
      if (specType === 'fromto') {
        const parsed = this.parseFromToValues(q.specification);
        payload.fromValue = parsed.from ? parseFloat(parsed.from) : null;
        payload.toValue = parsed.to ? parseFloat(parsed.to) : null;
        payload.value = null;
      } else if (specType === 'yesno') {
        payload.yesNo = q.specification.toLowerCase().trim() === 'yes';
        payload.value = null;
      } else {
        payload.value = q.specification || null;
      }

      if (q.categoryId) {
        payload.categoryId = q.categoryId;
      }

      this.checklistService.createQuestion(payload).subscribe({
        next: () => {
          completed++;
          if (completed === newQuestions.length) {
            const msg =
              duplicateCount > 0
                ? `${newQuestions.length} question(s) imported. ${duplicateCount} duplicate(s) skipped.`
                : `${newQuestions.length} question(s) imported successfully.`;
            this.alert.successAlert(msg);
            setTimeout(() => this.loadChecklists(), 500);
          }
        },
        error: () => {
          completed++;
          if (completed === newQuestions.length) {
            this.alert.errorAlertWrongCall();
          }
        },
      });
    });
  }

  parseFromToValues(value: string): { from: string; to: string } {
    if (!value) return { from: '', to: '' };

    const match = value.match(/([\d.]+)\s*[a-zA-Z]*\s*[-–]\s*([\d.]+)/);

    if (match) {
      return {
        from: match[1],
        to: match[2],
      };
    }
    const parts = value.split(/[-–]/);
    if (parts.length === 2) {
      return {
        from: parts[0].replace(/[^0-9.]/g, '').trim(),
        to: parts[1].replace(/[^0-9.]/g, '').trim(),
      };
    }
    return { from: value.replace(/[^0-9.]/g, ''), to: '' };
  }
  getSpecificationType(value: string): string {
    if (!value) return 'textbox';

    const val = value.toLowerCase().trim();

    if (val === 'yes' || val === 'no') return 'yesno';

    const rangeRegex = /\d[\d.]*\s*[-–]\s*\d[\d.]*|[<>]/;
    if (rangeRegex.test(val)) return 'fromto';

    return 'textbox';
  }
}
