import { Location } from '@angular/common';
import { AfterViewInit, Component, Input, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ProjectService } from 'src/app/services/project.service';
import { UserService } from 'src/app/services/user.service';
import { environment } from 'src/environments/environment';

@Component({
  selector: 'app-projecttabs',
  templateUrl: './projecttabs.component.html',
  styleUrls: ['./projecttabs.component.css'],
})
export class ProjecttabsComponent implements AfterViewInit, OnInit {
  activeTabIndex = 0;
  selectedTabIndex = 0;
  projectId: any;

  apiBaseUrl = environment.apiBaseUrl;
  cardImg = this.apiBaseUrl + '/api/Projects/GetProjectImage/';
  projectName: any;
  IsApproved: any;
  isProjectCopy: boolean = false;
  @Input() photo!: string;
  email: any;
  userRole: any;
  RetailFlag: boolean = false;

  constructor(
    private route: ActivatedRoute,
    private projectService: ProjectService,
    private userService: UserService,
    private location: Location
  ) {}

  ngOnInit(): void {
    this.projectId = this.route.snapshot.params['projectId'];
    var userdetails = JSON.parse(localStorage.getItem('User_data_obj') || '{}');
    this.email = userdetails.Email;

    this.userService.GetUserByEmail(this.email).subscribe((getUserEmail) => {
      this.userRole = getUserEmail[0].userRole;
    });
    this.projectService
      .getProjectById(this.projectId)
      .subscribe((projectdata) => {
        this.projectName = projectdata[0].projectName;
        this.IsApproved = projectdata[0].isApproved;
        this.isProjectCopy = projectdata[0].projectHierarchyFlag;
              this.RetailFlag = projectdata[0].retailFlag;

        this.getPhoto();
      });
  }

  getPhoto() {
    this.photo =
      this.apiBaseUrl + '/api/Projects/GetProjectImage/' + this.projectId;
  }

  ngAfterViewInit() {
    const storedTabIndex = localStorage.getItem('selectedTabIndex');
    if (storedTabIndex !== null) {
      this.selectedTabIndex = +storedTabIndex;
    }
  }
  onTabClick(index: number) {
    localStorage.setItem('activeTabIndex', index.toString());
    this.activeTabIndex = index;
  }
  onTabChange(event: any) {
    this.selectedTabIndex = event.index;
    localStorage.setItem('selectedTabIndex', this.selectedTabIndex.toString());
  }
  backButton() {
    this.location.back();
  }
}
