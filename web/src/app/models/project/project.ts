import { ActivityLogsByProject } from './ActivityLogsByProject';

export interface ProjectData {
  customerReferenceNumber: string;
  projectName: string;
  projectDescription: string;
  projectStage: string;
  country: string;
  city: string;
  buildingType: string;
  lastUpdatedBy: string;
  recBy: string;
  companyName: string;
  projectOwner: string;
}


export interface ProjectStageList {
  projectStage: string;
}
export interface GeoLocationList {
  geographicalLocation: string;
}

export interface CurrencyList {
  currency: string;
}
export interface CountryList {
  countryName: string;
  countryMobileCode: string;
}
export interface CityList {
  city: string;
}
export interface ConstructionProjectList {
  constructionProject: string;
}
export interface BuildingTypeList {
  buildingType: string;
}
export interface InternalUserList {
  userId: string;
  name: string;
}
export interface ProjectStatusList {
  projectStatus: string;
}

export interface GetAllProjectData {
  id: number;
  projectId: string;
  projectName: string;
  projectDescription: string;
  projectStage: string;
  geographicalLocation: string;
  country: string;
  city: string;
  buildingType: string;
  projectImage: string;
  masterProjectId: string;
  projectRevision: number;
  createdDate: Date;
  lastUpdatedBy: string;
  isApproved: boolean;
  isArchived: boolean;
  currency: string;
  price: string;
  approvedBy: string;
  approvalDate: string;
  recStartDate: string;
  recEndDate: string;
  recBy: string;
  revisions: number;
  activityLogsByProject: ActivityLogsByProject[];
}

export interface UpdateProject {
  ProjectId: string;
  ProjectName: string;
  customerReferenceNumber: string;
  ProjectDescription: string;
  ProjectStage: string;
  projectStatus: string;
  Country: string;
  City: string;
  BuildingType: string;
  IsArchived: boolean;
  Currency: string;
  IsApproved: boolean;
  ApprovedBy: string;
  ApprovalDate: Date;
  Message: string;
  AssignedUsers: string;
  mappingUsers: string;
  LastUpdatedBy: string;
  RecBy: string;
  uploadAccessUsers: string;
  retailFlag: boolean;
}
export interface UpdateProjectModel {
  ProjectId: string;
  ConstructionProject: string;
  ProjectName: string;
  customerReferenceNumber: string;
  ProjectDescription: string;
  ProjectStage: string;
  projectStatus: string;
  Country: string;
  City: string;
  BuildingType: string;
  IsArchived: boolean;
  Currency: string;
  IsApproved: boolean;
  ApprovedBy: string;
  ApprovalDate: Date;
  Message: string;
  AssignedUsers: string;
  mappingUsers: string;
  LastUpdatedBy: string;
  RecBy: string;
  UploadAccessUsers: string;
  retailFlag: boolean;
}

export interface UpdateRetailProjectModel {
  ProjectId: string;
  // ConstructionProject : string;
  ProjectName: string;
  ProjectDescription: string;
  projectStatus: string;
  Country: string;
  City: string;
  IsArchived: boolean;
  Currency: string;
  IsApproved: boolean;
  ApprovedBy: string;
  ApprovalDate: Date;
  Message: string;
  AssignedUsers: string;
  mappingUsers: string;
  LastUpdatedBy: string;
  RecBy: string;
  UploadAccessUsers: string;
  retailFlag: boolean;
}

export interface ForcastReportListModel {
  id: string;
  projectId: string;
  projectName: string;
  projectDescription: string;
  projectStage: string;
  // geographicalLocation: string;
  country: string;
  city: string;
  buildingType: string;
  projectImage: string;
  customerReferenceNumber: string;
  projectRevision: number;
  createdDate: string;
  lastUpdatedBy: string;
  isArchived: true;
  currency: string;
  isApproved: true;
  approvedBy: string;
  approvalDate: string;
  message: string;
  companyId: string;
  recStartDate: string;
  recEndDate: string;
  recBy: string;
  logStatus: boolean;
}
