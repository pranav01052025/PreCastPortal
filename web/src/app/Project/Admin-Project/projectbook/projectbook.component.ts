import {
  Component,
  ElementRef,
  EventEmitter,
  Input,
  OnInit,
  Output,
  Renderer2,
  ViewChild,
} from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { environment } from 'src/environments/environment';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { ActivityLogsByProject } from 'src/app/models/project/ActivityLogsByProject';
import { ProjectStatus } from 'src/app/models/project/ProjectStatus';
import { projectfilterdata } from 'src/app/models/project/projectFilterData';
import { ProjectListbyUserId } from 'src/app/models/project/ProjectListbyUserId';
import { GetUserListForSearch } from 'src/app/models/user/GetUserListForSearch';
import * as XLSX from 'xlsx';
import { DatePipe } from '@angular/common';
import { AlertsService } from 'src/app/services/alerts.service';
import { PdfGenerateService } from 'src/app/services/pdf-generate.service';
import {
  BuildingTypeList,
  CityList,
  CountryList,
  GetAllProjectData,
  ProjectData,
  ProjectStageList,
} from 'src/app/models/project/project';
import { ProjectService } from 'src/app/services/project.service';
import { CreateprojectComponent } from '../createproject/createproject.component';
import { UserService } from '../../../services/user.service';

@Component({
  selector: 'app-projectbook',
  templateUrl: './projectbook.component.html',
  styleUrls: ['./projectbook.component.css'],
})
export class ProjectbookComponent implements OnInit {
  submitted = false;
  GetProjectsByUser!: GetAllProjectData[];
  projectName: any;
  projectdata!: ProjectData;
  projectstagelist: ProjectStageList[] = [];
  buildingtypelist: BuildingTypeList[] = [];
  countryList: CountryList[] = [];
  cityList: CityList[] = [];
  public CreateProjectForm!: FormGroup;
  ProjectName: any;
  apiBaseUrl = environment.apiBaseUrl;
  cardImg = this.apiBaseUrl + '/api/Projects/GetProjectImage/';
  @ViewChild('avatarImg', { static: true }) avatarImgElement!: ElementRef;
  @Input() photo!: string;
  @Output() photoUpdated = new EventEmitter<string>();
  file: any;
  loginUserId: any;
  email: any;
  constructionProjectList: any;
  previews: string[] = [];
  displayedCards: any[] = [];
  displayedArchivedCards: any[] = [];
  cardCount = 4;
  loadIncrement = 4;
  SelectedConstructionProject: string | null = null;
  modalVisible = false;
  logActivity: any;
  projectId: any;
  GetArchivedProjects: any;
  lastAppliedFilter: any = null;
  showIsArchive: boolean = false;
  projectImage: any;
  activityLogsList: any[] = [];
  activityLogsByProject: ActivityLogsByProject[] = [];
  activityLogsByProjectInArchive: ActivityLogsByProject[] = [];
  projectStatus!: ProjectStatus;
  particularProjectStatus: any;
  userRole: any;
  allProjectData: any[] = [];
  allArchivedProjectData: any[] = [];
  isProjectAvailable = false;
  isArchivedProjectAvailable = false;
  SelectedProjectStatus = 'Active';
  SelectedProject = '';
  SelectedProjectNumber = '';
  SelectedQuotationNumber = '';
  SelectedfromDate: any;
  SelectedtoDate: any;
  SelectedProduct = '';
  SelectedCompany = '';
  SelectedCountry = '';
  SelectedUser = '';
  SelectedBuildingType = '';
  SelectedCity = '';
  SelectedProjectStage = '';
  public itemsPerPage = 10;
  pages: number = 1;
  isLoading = true;
  totalRecords = 0;
  isEnterpriseSearchOpen!: Boolean;
  isEnterpriseSearchFilter = true;
  hardwaresetList: any;
  companyList: any;
  quotationList: any;
  categoryId = '-';
  productList: any;
  userList: any;
  projectwisedata: any;
  AllProjectFilterData: projectfilterdata[] = [];
  loggedInUserCompany: any;
  loadBtnFlag = false;
  loadBtnArchiveFlag = false;
  projectListbyUserId: ProjectListbyUserId[] = [];
  hardwareSetListByUserId: any[] = [];
  userListForSearchData: GetUserListForSearch[] = [];
  public selectedItemsPerPage: number | undefined;
  productFinishCode: any = '-';
  token: any;
  userObj: any;
  obj: any;
  isShowOptionalSearch: boolean = false;
  RetailFlag = false;
  retailFlagForDialog: boolean = false;
  previousProjectValue: any;
  searchText: string = '';

  constructor(
    private projectservice: ProjectService,
    private formBuilder: FormBuilder,
    private router: Router,
    private UserService: UserService,
    private renderer: Renderer2,
    public dialog: MatDialog,
    private datePipe: DatePipe,
    private alertService: AlertsService,
    private PdfGenerateService: PdfGenerateService,
  ) {}

  ngOnInit(): void {
    localStorage.setItem('isEnterpriseSearchOpen', 'false');

    localStorage.setItem('activeTabIndex', ' ');
    localStorage.setItem('selectedTabIndex', ' ');

    this.CreateProjectForm = this.formBuilder.group({
      projectName: ['', Validators.required],
      customerReferenceNumber: ['', Validators.required],
      projectStage: ['', Validators.required],
      projectDescription: [''],
      country: ['', Validators.required],
      city: ['', Validators.required],
      buildingType: ['', Validators.required],
      lastUpdatedBy: ['', Validators.required],
      recBy: ['', Validators.required],
    });

    var userdetails = JSON.parse(localStorage.getItem('User_data_obj') || '{}');
    this.email = userdetails.Email;
    var token = localStorage.getItem('token');
    var user = localStorage.getItem('userId');
    this.userObj = {
      userId: user,
      token: token,
    };
    this.UserService.LoginUserStatus(this.userObj).subscribe({
      next: (res) => {
        if (res.isMatched == false) {
         
          this.obj = {
            email: userdetails.Email,
          };
          this.UserService.Logout(this.obj).subscribe({
            next: (res) => {
              this.router.navigate(['/signin']).then(() => {
                this.alertService.warningAlert(
                  'Access denied.Your account is active on another device.',
                );
              });
            },
            error: (err) => {
              this.alertService.errorAlertWrongCall();
            },
          });
          localStorage.clear();
        }
      },
    });
    this.UserService.GetUserByEmail(this.email).subscribe((getUserEmail) => {
      this.loginUserId = getUserEmail[0].userId;
      this.loggedInUserCompany = getUserEmail[0].company;
      this.userRole = getUserEmail[0].userRole;
      this.SelectedUser = this.loginUserId;

      if (
        this.userRole != 'Admin' &&
        this.userRole != 'Lead' &&
        this.userRole != 'User'
      ) {
        this.SelectedCompany = this.loggedInUserCompany;
        this.getAllProjectData();
        this.GetArchivedProjectsByUser();
        this.getAllProjectList();
      }
      this.getPhoto();
      this.pages = 1;
      this.getAllFiltersData();
      this.getProjectListByUserId();
      this.getUserListForSearch();
      this.getAllCompanyList();
      this.getAllUserList();
      this.getBuildingTypes();
      this.getCountryList();
      this.getCityList();
      this.getProjectStages();
      this.getAllConstructionProjectList(true);
    });
  }

  // Search
  getProjectListByUserId() {
    this.projectservice
      .getProjectListByUserId(this.loginUserId)
      .subscribe((projectList) => {
        this.projectListbyUserId = projectList;
      });
  }

  getUserListForSearch() {
    this.projectservice
      .getUserListForSearch()
      .subscribe((userListForSearch) => {
        this.userListForSearchData = userListForSearch;
      });
  }

  getAllCompanyList() {
    this.projectservice.getAllCompanyList().subscribe((companyList) => {
      this.companyList = companyList;
    });
  }

  getAllUserList() {
    this.projectservice.getAllUserList().subscribe((userList) => {
      this.userList = userList;
    });
  }

  getAllConstructionProjectList(RetailFlag: boolean) {
    this.projectservice
      .getAllConstructionProjectList(this.RetailFlag)
      .subscribe({
        next: (res) => {
          this.constructionProjectList = res;
        },
        error: (err) => {
          console.error(err);
        },
      });
  }

  getAllProjectList() {
    this.projectservice
      .getAllProjectList(this.loginUserId)
      .subscribe((Projectwisedata) => {
        this.projectwisedata = Projectwisedata;
      });
  }

  getBuildingTypes() {
    this.projectservice.getBuildingList().subscribe((res) => {
      this.buildingtypelist = res;
    });
  }

  getProjectStages() {
    this.projectservice.getProjectStageList().subscribe((res) => {
      this.projectstagelist = res;
    });
  }

  toggleEnterpriseSearch() {
    this.isEnterpriseSearchOpen = !this.isEnterpriseSearchOpen;

    if (this.isEnterpriseSearchOpen == true) {
      // Search
      this.getProjectListByUserId();
      this.pages = 1;
      // this.getAllFiltersData();
      this.getUserListForSearch();
      this.getAllCompanyList();
      this.getAllUserList();
      this.getBuildingTypes();
      this.getCountryList();
      this.getCityList();
      this.getProjectStages();
    }
    this.ResetData();
  }

  toggleArchivedProjects() {
    this.showIsArchive = !this.showIsArchive;
  }

  toggleEnterpriseSearchFilter() {
    this.isEnterpriseSearchFilter = !this.isEnterpriseSearchFilter;
  }

  FilterProject(event: any) {
    if (this.showIsArchive) {
      const searchQuery = event.target.value.toLowerCase();
      this.displayedArchivedCards = this.allArchivedProjectData.filter(
        (item: any) => item['projectName'].toLowerCase().includes(searchQuery),
      );

      if (
        this.cardCount > this.displayedArchivedCards.length ||
        this.cardCount > this.displayedArchivedCards.length - 1
      ) {
        this.loadBtnArchiveFlag = true;
      }
    } else {
      const searchQuery = event.target.value.toLowerCase();
      this.displayedCards = this.allProjectData.filter((item: any) =>
        item['projectName'].toLowerCase().includes(searchQuery),
      );
      if (
        this.cardCount > this.displayedCards.length ||
        this.cardCount > this.displayedCards.length - 1
      ) {
        this.loadBtnFlag = true;
      }
    }
  }

  openCreaterNewProjectDialog() {
    const dialogConfig: MatDialogConfig = {
      width: '31%',
      height: 'auto',
      data: {
        RetailFlag: this.retailFlagForDialog,
      },
    };
    const dialogRef = this.dialog.open(CreateprojectComponent, dialogConfig);
    dialogRef.afterClosed().subscribe((result) => {});
  }

  get f() {
    return this.CreateProjectForm.controls;
  }

  getAllProjectData() {
    this.projectservice
      .GetProjectsByUser(this.loginUserId)
      .subscribe((GetProjectsByUser) => {
        this.GetProjectsByUser = GetProjectsByUser.filter(
          (x: any) => x.retailFlag === false,
        );
        this.getPhoto();
        for (let data of this.GetProjectsByUser) {
          this.projectservice
            .getActivityLogsByProject(data.projectId)
            .subscribe((activityLogsByProject) => {
              this.activityLogsByProject = activityLogsByProject;
              this.activityLogsList.push(this.activityLogsByProject);
              data.activityLogsByProject = this.activityLogsByProject;
            });
        }
        this.displayedCards = this.GetProjectsByUser.slice(0, this.cardCount);
        this.allProjectData = this.GetProjectsByUser;

        if (this.displayedCards.length > 0) {
          this.isProjectAvailable = true;
        }
      });
  }

  getPhoto() {
    this.photo =
      this.apiBaseUrl + '/api/Projects/GetProjectImage/' + this.projectId;
  }

  GetArchivedProjectsByUser() {
    this.projectservice
      .GetArchivedProjectsByUser(this.loginUserId)
      .subscribe((GetArchivedProjectsByUser) => {
        this.GetArchivedProjects = GetArchivedProjectsByUser;
        this.getPhoto();
        for (let data of this.GetArchivedProjects) {
          this.projectservice
            .getActivityLogsByProject(data.projectId)
            .subscribe((activityLogsByProject) => {
              this.activityLogsByProjectInArchive = activityLogsByProject;
              data.activityLogsByProjectInArchive =
                this.activityLogsByProjectInArchive;
            });
        }

        this.displayedArchivedCards = this.GetArchivedProjects.slice(
          0,
          this.cardCount,
        );
        this.allArchivedProjectData = this.GetArchivedProjects;

        if (this.displayedArchivedCards.length > 0) {
          this.isArchivedProjectAvailable = true;
        }
      });
  }

  getCityList() {
    let data = this.SelectedCountry;
    this.SelectedCity = '';
    if (data === undefined || data === null || data === '') {
      data = '-';
    }
    this.projectservice.getCityList(data).subscribe((cityList) => {
      this.cityList = cityList;
    });
  }

  getCountryList() {
    this.projectservice.getAllCountriesList().subscribe((countryList) => {
      this.countryList = countryList;
    });
  }

  addPhoto(event: any) {
    const file = event.target.files[0];
    this.file = file;

    this.readImage(file)
      .then((result: string) => {
        this.avatarImgElement.nativeElement.src = result;
      })
      .catch((error: any) => {});

    this.previews = [];
    this.readSelectedFiles(event.target.files)
      .then((results: string[]) => {
        this.previews = results;
      })
      .catch((error: any) => {});
  }

  readImage(file: File): Promise<string> {
    return new Promise<string>((resolve, reject) => {
      const reader = new FileReader();
      reader.onload = () => {
        resolve(reader.result as string);
      };
      reader.onerror = (error) => {
        reject(error);
      };
      reader.readAsDataURL(file);
    });
  }

  readSelectedFiles(files: File[]): Promise<string[]> {
    const promises: Promise<string>[] = [];
    for (const file of files) {
      promises.push(this.readImage(file));
    }
    return Promise.all(promises);
  }

  projectDetails(projectdata: GetAllProjectData) {
    const uri = this.router.navigate([
      'home/projectdetails',
      projectdata.projectId,
    ]);
  }

  projectDetailsdata(allProjectfilterData: projectfilterdata) {
    this.router.navigate([
      'home/projectdetails',
      allProjectfilterData.projectId,
    ]);
  }

  loadMore(): void {
    if (this.cardCount < this.GetProjectsByUser.length) {
      this.cardCount += this.loadIncrement;
      this.displayedCards = this.GetProjectsByUser.slice(0, this.cardCount);
    }

    if (
      this.cardCount > this.GetProjectsByUser.length ||
      this.cardCount > this.GetProjectsByUser.length - 1
    ) {
      this.loadBtnFlag = true;
    }
  }

  loadMoreArchive(): void {
    if (this.cardCount < this.GetArchivedProjects.length) {
      this.cardCount += this.loadIncrement;
      this.displayedArchivedCards = this.GetArchivedProjects.slice(
        0,
        this.cardCount,
      );
    }

    if (
      this.cardCount > this.GetArchivedProjects.length ||
      this.cardCount > this.GetArchivedProjects.length - 1
    ) {
      this.loadBtnArchiveFlag = true;
    }
  }

  reloadCurrentRoute() {
    this.getAllProjectData();
    this.GetArchivedProjectsByUser();
    let currentUrl = this.router.url;
    this.router.navigateByUrl('/', { skipLocationChange: true }).then(() => {
      this.router.navigate([currentUrl]);
    });
  }

  hideModal() {
    this.modalVisible = false;
    const modalBackdrop = document.getElementsByClassName('modal-backdrop')[0];
    if (modalBackdrop) {
      this.renderer.removeChild(document.body, modalBackdrop);
    }
  }

  showEntries(NumberOfRecords: number) {
    this.itemsPerPage = NumberOfRecords;
  }

  showAllEntries() {
    this.itemsPerPage = this.AllProjectFilterData.length;
  }

  ResetData() {
    if (
      this.userRole === 'Admin' ||
      this.userRole === 'Lead' ||
      this.userRole === 'User'
    ) {
      this.SelectedProject = '';
      this.SelectedProduct = '';
      this.SelectedCompany = '';
      this.SelectedConstructionProject = null;

      this.SelectedProjectStatus = '';
      this.SelectedBuildingType = '';
      this.SelectedCountry = '';
      this.SelectedCity = '';
      this.SelectedProjectStage = '';
      this.SelectedProjectNumber = '';
      this.SelectedQuotationNumber = '';
      this.SelectedfromDate = '';
      this.SelectedtoDate = '';
      this.pages = 1;
      this.getAllFiltersData();
    } else {
      this.SelectedProject = '';
      this.SelectedProduct = '';
      this.SelectedConstructionProject = null;

      this.SelectedCountry = '';
      this.SelectedBuildingType = '';
      this.SelectedCity = '';
      this.SelectedProjectStage = '';
      this.SelectedProjectNumber = '';
      this.SelectedQuotationNumber = '';
      this.SelectedfromDate = '';
      this.SelectedtoDate = '';
      this.pages = 1;
      this.getAllFiltersData();
    }
  }

  sortKey: any;
  sortReverse: boolean = false;
  sort(property: keyof projectfilterdata) {
    this.sortKey = property;
    this.sortReverse = !this.sortReverse;

    this.AllProjectFilterData.sort((a, b) => {
      if (a[property] < b[property]) {
        return this.sortReverse ? 1 : -1;
      } else if (a[property] > b[property]) {
        return this.sortReverse ? -1 : 1;
      } else {
        return 0;
      }
    });
  }

  getAllFiltersData(flag = false) {
    if (flag) this.pages = 1;
    this.loadBtnFlag = true;
    if (
      this.userRole == 'Admin' ||
      this.userRole == 'Lead' ||
      this.userRole == 'User' ||
      this.isEnterpriseSearchOpen
    ) {
      const formattedFromDate = this.datePipe.transform(
        this.SelectedfromDate,
        'dd-MM-yyyy',
      );
      const formattedToDate = this.datePipe.transform(
        this.SelectedtoDate,
        'dd-MM-yyyy',
      );
      const formattedQuotationNumber = this.SelectedQuotationNumber?.replace(
        /\//g,
        '@',
      );

      const filterData = {
        projectNo: this.SelectedProjectNumber?.length
          ? this.SelectedProjectNumber
          : '-',
        projectId: this.SelectedProject?.length ? this.SelectedProject : '-',
        companyId: this.SelectedCompany?.length ? this.SelectedCompany : '-',
        constructionProject: this.SelectedConstructionProject?.length
          ? this.SelectedConstructionProject
          : '-',
        country: this.SelectedCountry?.length ? this.SelectedCountry : '-',
        productId: this.SelectedProduct?.length ? this.SelectedProduct : '-',
        userId: this.SelectedUser?.length ? this.SelectedUser : '-',
        projectStatus: this.SelectedProjectStatus?.length
          ? this.SelectedProjectStatus
          : '-',
        buildingType: this.SelectedBuildingType?.length
          ? this.SelectedBuildingType
          : '-',
        city: this.SelectedCity?.length ? this.SelectedCity : '-',
        projectStage: this.SelectedProjectStage?.length
          ? this.SelectedProjectStage
          : '-',
        quotationNo: formattedQuotationNumber?.length
          ? formattedQuotationNumber
          : '-',
        fromDate: formattedFromDate ?? '-',
        toDate: formattedToDate ?? '-',
        pageNumber: this.pages,
        itemsPerPage: this.itemsPerPage,
        retailFlag: this.RetailFlag,
      };

      this.projectservice.getAllFilterData(filterData).subscribe({
        next: (res) => {
          this.AllProjectFilterData = res.projectData;
          this.totalRecords = res.totalRecords;
          this.isLoading = false;
          this.lastAppliedFilter = filterData;
        },
        error: () => {
          this.isLoading = false;
        },
      });
    }
  }

  exportExcel() {
    let exportFilter = this.lastAppliedFilter;

    if (!exportFilter) {
      exportFilter = {
        ...this.lastAppliedFilter,
        pageNumber: 1,
        itemsPerPage: this.totalRecords,
      };
    } else {
      exportFilter = {
        ...exportFilter,
        pageNumber: 1,
        itemsPerPage: this.totalRecords,
      };
    }

    this.projectservice.getAllFilterData(exportFilter).subscribe(
      (res: any) => {
        if (!res || !res.projectData || res.projectData.length === 0) {
          this.alertService.warningAlert('No records available to export.');
          return;
        }

        const exportData = res.projectData.map((project: any) => ({
          'Construction Project': project.constructionProject || '-',
          'Project Name': project.projectName,
          'Latest Quotation No.': project.latestQuotationNo || '-',
          'Door Count': project.doorCount ?? 0,
          'Project Value': project.projectValue || '-',
          Status: project.projectStatus,
          Company: project.companyName,
          'Project Owner': project.projectOwner,
          'Project Owner Email': project.contactEmail,
          'Project Owner Mobile': project.contactMobile,
          'Created Date': this.formatDateForExcel(project.createdDate),
          'Last Modified Date': this.formatDateForExcel(
            project.lastModifiedDate,
          ),
        }));

        const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(exportData);
        const wb: XLSX.WorkBook = XLSX.utils.book_new();
        XLSX.utils.book_append_sheet(wb, ws, 'Projects');
        XLSX.writeFile(wb, 'Project_List.xlsx');
      },
      (error) => {
        console.error('Export error:', error);
        this.alertService.errorAlertWrongCall();
      },
    );
  }

  formatDateForExcel(date: any): string {
    const parsedDate = new Date(date);
    if (isNaN(parsedDate.getTime())) {
      return '';
    }

    const day = parsedDate.getDate().toString().padStart(2, '0');
    const month = (parsedDate.getMonth() + 1).toString().padStart(2, '0');
    const year = parsedDate.getFullYear();

    let hours = parsedDate.getHours();
    const minutes = parsedDate.getMinutes().toString().padStart(2, '0');
    const ampm = hours >= 12 ? 'PM' : 'AM';
    hours = hours % 12 || 12;

    return `${day}-${month}-${year} ${hours}:${minutes} ${ampm}`;
  }

  onFromDateChange() {
    if (this.SelectedtoDate && this.SelectedtoDate < this.SelectedfromDate) {
      this.SelectedtoDate = this.SelectedfromDate;
    }
  }

  onToDateChange() {
    if (this.SelectedfromDate && this.SelectedfromDate > this.SelectedtoDate) {
      this.SelectedfromDate = this.SelectedtoDate;
    }
  }

  exportPdf(pdfFileName: string) {
    const exportFilter = {
      ...this.lastAppliedFilter,
      pageNumber: 1,
      itemsPerPage: this.totalRecords,
    };

    this.projectservice.getAllFilterData(exportFilter).subscribe(
      (res: any) => {
        if (!res || !res.projectData || res.projectData.length === 0) {
          this.alertService.warningAlert('No records available to export.');
          return;
        }

        const fileName = pdfFileName;

        const Columnwidths = [4, 3, 4, 2, 3, 2, 2.5, 2.5, 3, 3, 3, 3];

        const customHeaders = [
          'Construction Project',
          'Project Name',
          'Latest Quotation No',
          'Door Count',
          'Project Value',
          'Status',
          'Company',
          'Project Owner',
          'Project Owner Email',
          'Project Owner Mobile',
          'Created Date',
          'Last Modified Date',
        ];

        const mappedData = res.projectData.map((item: any) => {
          const createdDate = item.createdDate
            ? this.formatDateforPdf(new Date(item.createdDate))
            : '';

          const lastModifiedDate = item.lastModifiedDate
            ? this.formatDateforPdf(new Date(item.lastModifiedDate))
            : '';

          return {
            'Construction Project': item.constructionProject || '-',
            'Project Name': item.projectName,
            'Latest Quotation No': item.latestQuotationNo || '-',
            'Door Count': item.doorCount ?? 0,
            'Project Value': item.projectValue || '-',
            Status: item.projectStatus,
            Company: item.companyName,
            'Project Owner': item.projectOwner,
            'Project Owner Email': item.contactEmail,
            'Project Owner Mobile': item.contactMobile,
            'Created Date': createdDate,
            'Last Modified Date': lastModifiedDate,
          };
        });

        this.PdfGenerateService.generatePdf(
          mappedData,
          fileName,
          Columnwidths,
          customHeaders,
        ).subscribe(
          (response: Blob) => {
            const downloadLink = document.createElement('a');
            const objectUrl = URL.createObjectURL(response);
            downloadLink.href = objectUrl;
            downloadLink.download = fileName;
            downloadLink.click();
            URL.revokeObjectURL(objectUrl);
          },
          (error: any) => {
            console.error('Error generating PDF', error);
            this.alertService.errorAlertWrongCall();
          },
        );
      },
      (error) => {
        console.error('PDF Export error:', error);
        this.alertService.errorAlertWrongCall();
      },
    );
  }

  formatDateforPdf(date: Date): string {
    if (!date) {
      return '';
    }
    const day = date.getDate().toString().padStart(2, '0');
    const month = (date.getMonth() + 1).toString().padStart(2, '0');
    const year = date.getFullYear();
    let hours = date.getHours();
    const minutes = date.getMinutes().toString().padStart(2, '0');
    const ampm = hours >= 12 ? 'PM' : 'AM';
    hours = hours % 12 || 12;

    return `${day}-${month}-${year} ${hours}:${minutes} ${ampm}`;
  }

  showOptionalSearch(event: any) {
    this.isShowOptionalSearch = event.target.checked;
    this.resetAdvancedSearch();
  }

  loadPaginationData(page: number) {
    this.pages = page;
    this.getAllFiltersData();
  }

  capitalizeWords(input: string): string {
    if (!input) return input;
    return input
      .split(' ')
      .map((word) => {
        return word.charAt(0).toUpperCase() + word.slice(1).toLowerCase();
      })
      .join(' ');
  }

  resetAdvancedSearch() {
    this.SelectedQuotationNumber = '';
    this.SelectedfromDate = null;
    this.SelectedtoDate = null;
    this.SelectedCity = '';
    this.SelectedCompany = '';
    this.SelectedConstructionProject = null;
  }

  onProjectChange(value: any) {
    this.previousProjectValue = value;
  }

  onSearch(event: any) {
    this.searchText = event.term;
  }

  onProjectBlur() {
    if (!this.SelectedConstructionProject && this.searchText) {
      this.SelectedConstructionProject = this.searchText;
    }
  }
}
