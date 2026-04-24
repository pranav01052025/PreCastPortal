import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { Router } from '@angular/router';
import { MatPaginator, PageEvent } from '@angular/material/paginator';
import { CreateCompanyComponent } from '../Company/create-company/create-company.component';
import { CompanyService } from '../Services/company.service';
import { EditCompanyComponent } from '../Company/edit-company/edit-company.component';
import { CreateCompanyContactComponent } from '../CompanyContact/create-company-contact/create-company-contact.component';
import { CompanyContactService } from '../Services/company-contact.service';
import { EditCompanyContactComponent } from '../CompanyContact/edit-company-contact/edit-company-contact.component';
import { ColDef } from 'ag-grid-community';
import { GetAllProjectData } from 'src/app/models/project/project';
import { AlertsService } from 'src/app/services/alerts.service';
import { GetAllContactData } from '../Models/contacthub_models';
import { ActionButtonComponent } from 'src/app/action-button/action-button.component';
import { FormBuilder, FormGroup } from '@angular/forms';
import { MasterService } from '../Services/master.service';
import { log } from 'fabric/fabric-impl';

@Component({
  selector: 'app-company-dashboard',
  templateUrl: './company-dashboard.component.html',
  styleUrls: ['./company-dashboard.component.css'],
})
export class CompanyDashboardComponent implements OnInit {
  @Output() companyIDEmitter = new EventEmitter<string>(); // Emits cID
  CompanyForm!: FormGroup;
  companies: any[] = [];
  contacts: any[] = [];
  industries: any[] = [];
  projects: any[] = [];
  countries: any[] = [];
  cities: any[] = [];
  Company: any;
  Contact: any;

  filteredCompanies: any[] = [];
  filteredContacts: string[] = [];
  filteredIndustry: string[] = [];
  filteredProject: string[] = [];
  filteredCountry: string[] = [];
  filteredCity: string[] = [];
  companyContacts: { [companyID: string]: any[] } = {};
  companyProjects: { [companyID: string]: any[] } = {};

  projectList: GetAllProjectData[] = [];
  contactList: GetAllContactData[] = [];
  rowHeight = 52;
  maxHeight = 65;
  columnDefs: ColDef[] = [];
  columnDefsCont: ColDef[] = [];
  defaultColDef: any;
  pageIndex = 0;
  isExpanded = false;
  filterForm!: FormGroup;
  IndustryOptions: any;
  countryList: any;
  cityList: any;
  totalCompanies: any;
  pageSize = 20;

  constructor(
    private dialog: MatDialog,
    private router: Router,
    private companyService: CompanyService,
    private companyContactService: CompanyContactService,
    private alert: AlertsService,
    private fb: FormBuilder,
    private masterService: MasterService
  ) {
    this.CompanyForm = this.fb.group({
      companyName: [''],
      contactName: [''],
      industryName: [''],
      projectName: [''],
      countryName: [''],
      cityName: [''],
    });
  }

  ngOnInit(): void {
    this.getIndustryList();
    this.getCountryList();
    this.applyfilter();
    this.loadResizableProjectData(this.projectList);
  }

  onPageChanged(event: PageEvent) {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.applyfilter();
  }

  onPanelOpened(companyID: string) {
    this.loadCompanyContacts(companyID);
    this.loadCompanyProjects(companyID);
  }
  loadCompanyContacts(companyID: string): void {
    if (this.companyContacts[companyID]) {
      return;
    }
    this.companyContactService
      .GetCompanyContactsByCompanyID(companyID)
      .subscribe({
        next: (res: any) => (
          (this.companyContacts[companyID] = res), (this.contactList = res)
        ),
        error: (err: any) =>
          console.error(`Error fetching contacts for ${companyID}:`, err),
      });
  }

  loadCompanyProjects(companyID: string): void {
    if (this.companyProjects[companyID]) {
      return;
    }
    this.companyService.GetCompanyProjectsByCompanyID(companyID).subscribe({
      next: (res: any) => (
        (this.companyProjects[companyID] = res), (this.projectList = res)
      ),
      error: (err: any) =>
        console.error(`Error fetching contacts for ${companyID}:`, err),
    });
  }

  openEditCompanyDialog(companyId: string): void {
    const dialogConfig: MatDialogConfig = {
      width: '70%',
      height: 'auto',
      data: {
        companyID: companyId,
      },
    };
    this.dialog.open(EditCompanyComponent, dialogConfig);
  }

  openNewCompanyDialog(): void {
    this.dialog.open(CreateCompanyComponent, {
      width: '60%',
      height: 'auto',
    });
  }

  openNewContactDialog(companyID: string): void {
    const dialogConfig: MatDialogConfig = {
      width: '50%',
      height: 'auto',
      data: {
        companyID: companyID,
      },
    };
    this.dialog.open(CreateCompanyContactComponent, dialogConfig);
  }

  openEditContactDialog(companyContactID: string, companyID: string): void {
    const dialogConfig: MatDialogConfig = {
      width: '50%',
      height: 'auto',
      data: {
        companyContactID: companyContactID,
        companyID: companyID,
      },
    };
    this.dialog.open(EditCompanyContactComponent, dialogConfig);
  }

  projectDetailsdata(allProjectfilterData: any) {
    this.router.navigate([
      'home/projectdetails',
      allProjectfilterData.projectId,
    ]);
  }

  getProjectTableHeight(): string {
    const headerHeight = 50;
    const rowCount = this.projectList.length;
    const calculatedHeight = rowCount * this.rowHeight;
    const maxHeightInPixels = (this.maxHeight / 100) * window.innerHeight;
    const minHeight = this.rowHeight + headerHeight;
    //return `${Math.max(Math.min(calculatedHeight + headerHeight, maxHeightInPixels), minHeight)}px`;
    return '30vh';
  }

  projectNameRenderer(params: any): string {
    return `<a (click)="onSelect(params.data)" class="projectTitle">${params.value}</a>`;
  }

  onSelect(Project: any) {
    this.router.navigate(['home/projectdetails', Project.projectId]);
  }

  loadResizableProjectData(response: any) {
    this.columnDefs = [
      {
        headerName: 'Project Name',
        field: 'projectName',
        flex: 1,
        cellClass: 'border-right',
        cellRenderer: this.projectNameRenderer,
        onCellClicked: (params) => {
          const project = params.data;
          this.onSelect(project);
        },
      },
      {
        headerName: 'Project Name',
        field: 'projectName',
        resizable: true,
        flex: 1,
        cellClass: 'border-right',
      },
      {
        headerName: 'Project Stage',
        field: 'projectStage',
        resizable: true,
        flex: 1,
        cellClass: 'border-right',
      },
      {
        headerName: 'Project Status',
        field: 'projectStatus',
        resizable: true,
        flex: 1,
        cellClass: 'border-right',
      },
      {
        headerName: 'Country',
        field: 'country',
        resizable: true,
        flex: 1,
        cellClass: 'border-right',
      },
      {
        headerName: 'City',
        field: 'city',
        resizable: true,
        flex: 1,
        cellClass: 'border-left',
      },
    ];

    this.columnDefsCont = [
      {
        headerName: 'Contact Name',
        field: 'contactName',
        resizable: true,
        flex: 1,
        cellClass: 'border-right',
      },
      {
        headerName: 'Job Title',
        field: 'jobTitleID',
        resizable: true,
        flex: 1,
        cellClass: 'border-right',
      },
      {
        headerName: 'Country',
        field: 'countryID',
        resizable: true,
        flex: 1,
        cellClass: 'border-right',
      },
      {
        headerName: 'City',
        field: 'cityID',
        resizable: true,
        flex: 1,
        cellClass: 'border-right',
      },
      {
        headerName: 'Mobile No.1',
        field: 'mobileNo1',
        resizable: true,
        flex: 1,
        cellClass: 'border-right',
      },
      {
        headerName: 'Landline No.1',
        field: 'landlineNo1',
        resizable: true,
        flex: 1,
        cellClass: 'border-right',
      },
      {
        headerName: 'Email',
        field: 'emailID',
        resizable: true,
        flex: 1,
        cellClass: 'border-right',
      },
      {
        headerName: 'Action',
        field: 'action',
        cellRenderer: ActionButtonComponent,

        cellRendererParams: {
          contactHubClicked: this.openEditContactDialog.bind(this),
          contactHubDelete: this.deleteContact.bind(this),
          editContactHub: 'edit',
          deleteContactHub: 'delete',
        },
        resizable: true,
        flex: 1,
        cellClass: 'border-left',
      },
    ];

    if (response && response.length > 0) {
      this.projectList = response.projects || [];
      this.contactList = response.contacts || [];
    } else {
      this.projectList = [];
      this.contactList = [];
    }

    this.pageIndex = 0;

    this.defaultColDef = {
      resizable: true,
    };
  }

  getContactTableHeight(): string {
    const headerHeight = 50;
    const rowCount = this.contactList.length;
    const calculatedHeight = rowCount * this.rowHeight;
    const maxHeightInPixels = (this.maxHeight / 100) * window.innerHeight;
    const minHeight = this.rowHeight + headerHeight;
    return `40vh`;
  }

  deleteCompany(data: any) {
    const companyToDelete = { id: data };

    this.alert.alertForDelete().subscribe((result) => {
      if (result.isConfirmed) {
        this.companyService.DeleteCompany(companyToDelete).subscribe({
          next: (response) => {
            if (response.statusCode === 200) {
              this.alert.successAlert(response.message);
              this.applyfilter();
              setTimeout(() => window.location.reload(), 3000);
            } else {
              this.alert.errorAlert(response.message);
            }
          },
          error: (err) => {
            this.alert.errorAlert(
              err?.error?.message || 'Something went wrong.'
            );
          },
        });
      }
    });
  }

  deleteContact(data: any) {
    this.Contact = {
      id: data,
    };
    this.alert.alertForDelete().subscribe((result) => {
      if (result.isConfirmed) {
        this.companyService.DeleteContact(this.Contact).subscribe({
          next: (response) => {
            if (response.statusCode == 200) {
              this.alert.successAlert(response.message);
              this.applyfilter();
              setTimeout(() => window.location.reload(), 3000);
            } else {
              this.alert.errorAlert(response.message);
            }
          },
          error: (err) => {
            this.alert.errorAlert(
              err?.error?.message || 'Something went wrong.'
            );
          },
        });
      }
    });
  }

  resetdata() {
    this.CompanyForm.reset();
    this.pageIndex = 0;
    this.pageSize = 20;
    this.applyfilter();
  }

  applyfilter(flag = false) {
    if (flag) this.pageIndex = 0;

    const data = {
      // companyName: this.CompanyForm.get('companyName')?.value?.toLowerCase():'-',
      // contactName: this.CompanyForm.get('contactName')?.value?.toLowerCase(),
      // industryName: this.CompanyForm.get('industryName')?.value?.toLowerCase(),
      // project: this.CompanyForm.get('projectName')?.value?.toLowerCase(),
      // country: this.CompanyForm.get('countryName')?.value?.toLowerCase(),
      // city: this.CompanyForm.get('cityName')?.value?.toLowerCase(),
      companyName:
        this.CompanyForm.get('companyName')?.value?.toLowerCase() || '-',
      contactName:
        this.CompanyForm.get('contactName')?.value?.toLowerCase() || '-',
      industryName:
        this.CompanyForm.get('industryName')?.value?.toLowerCase() || '-',
      project: this.CompanyForm.get('projectName')?.value?.toLowerCase() || '-',
      country: this.CompanyForm.get('countryName')?.value?.toLowerCase() || '-',
      city: this.CompanyForm.get('cityName')?.value?.toLowerCase() || '-',
    };

    this.companyContactService
      .GetCompanyFilter(data, this.pageIndex + 1, this.pageSize)
      .subscribe((res) => {
        this.companies = res.data;
        this.filteredCompanies = res.data;
        this.totalCompanies = res.totalRecords;
      });
  }

  ExportToPdf() {
    const data = {
      companyName:
        this.CompanyForm.get('companyName')?.value?.toLowerCase() || '-',
      industryName:
        this.CompanyForm.get('industryName')?.value?.toLowerCase() || '-',
      contactName:
        this.CompanyForm.get('contactName')?.value?.toLowerCase() || '-',
      project: this.CompanyForm.get('projectName')?.value?.toLowerCase() || '-',
      country: this.CompanyForm.get('countryName')?.value?.toLowerCase() || '-',
      city: this.CompanyForm.get('cityName')?.value?.toLowerCase() || '-',
    };
    this.companyService.ContactHubGeneratePdf(data).subscribe(
      (response: Blob) => {
        const downloadLink = document.createElement('a');
        const objectUrl = URL.createObjectURL(response);
        downloadLink.href = objectUrl;
        downloadLink.download = 'ContactHub.pdf';
        downloadLink.click();
        URL.revokeObjectURL(objectUrl);
      },
      (error: any) => {
        console.error('Error generating PDF', error);
      }
    );
  }

  getIndustryList() {
    this.masterService.GetAllIndustry().subscribe((res: any) => {
      this.IndustryOptions = res;
    });
  }
  getCityList() {
    let data = this.CompanyForm.get('countryName')?.value;
    this.masterService.getCitiesByCountry(data).subscribe((cityList: any) => {
      this.cityList = cityList;
    });
  }

  getCountryList() {
    this.masterService.getAllCountries().subscribe((countryList: any) => {
      this.countryList = countryList;
    });
  }
}