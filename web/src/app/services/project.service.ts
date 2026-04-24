import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from 'src/environments/environment';
import {
  BuildingTypeList,
  CityList,
  CountryList,
  CurrencyList,
  GeoLocationList,
  ProjectStageList,
  ProjectStatusList,
} from '../models/project/project';
import { Observable } from 'rxjs';


@Injectable({
  providedIn: 'root',
})
export class ProjectService {
  apiBaseUrl = environment.apiBaseUrl;
  chunkSize = 5 * 1024 * 1024;
  constructor(private http: HttpClient) {}
  GetProjectsByUser(userId: any): Observable<any> {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/GetProjectsByUser/' + userId,
    );
  }

  getAllArcConstructionProjectList() {
    return this.http.get<any[]>(
      this.apiBaseUrl + '/api/Search/GetArcConstructionProjectList',
    );
  }

  CreateProject(UserObj: any): Observable<any> {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Projects/CreateProject/',
      UserObj,
    );
  }

  CreateRetailProject(UserObj: any): Observable<any> {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Projects/CreateRetailProject/',
      UserObj,
    );
  }

  GetConstructionProjectName(): Observable<any> {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/GetConstructionProjectName/',
    );
  }

  makeChunks(fileToChunk: any) {
    const totalChunks = Math.ceil(fileToChunk.size / this.chunkSize);
    const chunkArray = [];
    for (let i = 0; i < totalChunks; i++) {
      const start = i * this.chunkSize;
      const end = Math.min(start + this.chunkSize, fileToChunk.size);
      const chunk = fileToChunk.slice(start, end);
      chunkArray.push(chunk);
    }
    return chunkArray;
  }

  async uploadImageChunk(file: any, id: string) {
    const totalChunks = Math.ceil(file.size / this.chunkSize);
    const chunkArray = this.makeChunks(file);
    for (let i = 0; i < chunkArray.length; i++) {
      const content = chunkArray[i];
      const index = i;
      const fileName = file.name;
      const formData = new FormData();
      formData.append('file', new Blob([content]), fileName);
      formData.append('data', id);
      formData.append('currentIndex', index.toString());
      formData.append('totalCount', totalChunks.toString());
      try {
        const url = `${this.apiBaseUrl}/api/Image/SaveProjectImage`;
        const options = {
          headers: new HttpHeaders().set('Accept', 'application/json'),
        };

        await this.http.post<any>(url, formData, options).toPromise();
        if (i === totalChunks - 1) {
          return await this.http.post<any>(url, formData, options).toPromise();
        }
      } catch (error) {
        console.error('Error uploading chunk', error);
        break;
      }
    }
    return 1;
  }

  uploadImage(id: any, file: any): Observable<any> {
    const apiUrl = this.apiBaseUrl + '/api/Image/SaveImageData/';
    const formData = new FormData();
    if (file != null) {
      formData.append('file', file, file.name);
    }
    formData.append('data', id);

    const options = {
      headers: new HttpHeaders().set('Accept', 'application/json'),
    };

    return this.http.post<any>(apiUrl, formData, options);
  }

  uploadProductImage(id: any, file: any): Observable<any> {
    const apiUrl = this.apiBaseUrl + '/api/Product/SaveProductImage/' + id;
    const formData = new FormData();
    if (file != null) {
      formData.append('file', file, file.name);
    }

    const options = {
      headers: new HttpHeaders().set('Accept', 'application/json'),
    };

    return this.http.post<any>(apiUrl, formData, options);
  }

  getBuildingList(): Observable<BuildingTypeList[]> {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/BuildingTypeList/',
    );
  }

  getCityList(country: any): Observable<CityList[]> {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/CityList/' + country,
    );
  }

  getCountryCode(country: any): Observable<any> {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/GetCountryCode/' + country,
    );
  }

  getCountryList(location: any): Observable<CountryList[]> {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/CountryList/' + location,
    );
  }

  getAllCountriesList(): Observable<CountryList[]> {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/AllCountriesList',
    );
  }

  getCurrencyList(): Observable<CurrencyList[]> {
    return this.http.get<any>(this.apiBaseUrl + '/api/Projects/CurrencyList/');
  }

  getGeoLocationList(): Observable<GeoLocationList[]> {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/GeoLocationList/',
    );
  }

  getProjectStatusList(): Observable<ProjectStatusList[]> {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/ProjectStatusList/',
    );
  }

  getProjectStatusListForRetail(): Observable<ProjectStatusList[]> {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/ProjectStatusListForRetail/',
    );
  }

  getProjectListForForecastReport(): Observable<GeoLocationList[]> {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/GetProjectListForForecastReport',
    );
  }

  getProjectStageList(): Observable<ProjectStageList[]> {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/ProjectStageList/',
    );
  }

  getAllProjects() {
    return this.http.get<any>(this.apiBaseUrl + '/api/Projects');
  }

  getProjectById(projectId: any) {
    return this.http.get<any>(this.apiBaseUrl + '/api/Projects/' + projectId);
  }

  GetInternalUsers() {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/GetInternalUsers',
    );
  }

  UpdateProject(UserObj: any): Observable<any> {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Projects/UpdateProject/',
      UserObj,
    );
  }

  UpdateRetailProject(UserObj: any): Observable<any> {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Projects/UpdateRetailProject/',
      UserObj,
    );
  }

  UpdateProjectByUser(UserObj: any): Observable<any> {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Projects/UpdateProjectByUser/',
      UserObj,
    );
  }

  getProjectImage(projectId: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/GetProjectImage/' + projectId,
    );
  }

  GetArchivedProjectsByUser(userId: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/GetArchivedProjectsByUser/' + userId,
    );
  }

  GetAssignedUsers(projectId: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/GetAssignedUsers/' + projectId,
    );
  }

  GetUploadAccessUsers(projectId: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/GetUploadAccessUsers/' + projectId,
    );
  }

  getNotApprovedProjectList() {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/NotApprovedProjectList/',
    );
  }

  getProjectwiseQuotations(projectId: any, userId: any, scheduleRevision: any) {
    return this.http.get<any>(
      this.apiBaseUrl +
        '/api/Quotation/GetProjectwiseQuotations/' +
        projectId +
        '/' +
        userId +
        '/' +
        scheduleRevision,
    );
  }

  getProjectJobOrders(projectId: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Quotation/GetProjectJobOrderList/' + projectId,
    );
  }

  getIsoQuotations(projectId: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Quotation/getIsoQuotations/' + projectId,
    );
  }

  getActivityLogsByProject(projectId: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/ActivityLogsByProject/' + projectId,
    );
  }

  getProjectStatus(projectId: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/GetProjectStatus/' + projectId,
    );
  }

  getCompanyByUserId(UserId: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/GetCompanyByUserId/' + UserId,
    );
  }

  getCompanySpecificUserList(projectId: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/GetCompanySpecificUserList/' + projectId,
    );
  }

  getCompanySpecificUserListForRetail(projectId: any) {
    return this.http.get<any>(
      this.apiBaseUrl +
        '/api/Projects/GetCompanySpecificUserListForRetail/' +
        projectId,
    );
  }
  getApprovedProjectList() {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/GetApprovedProjectList',
    );
  }

  getProjectListByHardwareList() {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/HardwareSet/GetHardwareSetContainingProjects',
    );
  }

  CopyProject(ProjectObj: any): Observable<any> {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Projects/CopyProject/',
      ProjectObj,
    );
  }

  CopyRetailProject(ProjectObj: any): Observable<any> {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Projects/CopyRetailProject/',
      ProjectObj,
    );
  }

  getProjectwiseSamples(projectId: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Document/GetProjectSampleList/' + projectId,
    );
  }

  getTechnicalSubmittals(projectId: any) {
    return this.http.get<any>(
      this.apiBaseUrl +
        '/api/Document/GetProjectTechnicalSubmittalList/' +
        projectId,
    );
  }

  getProjectTenderDocument(projectId: any) {
    return this.http.get<any>(
      this.apiBaseUrl +
        '/api/Document/GetProjectTenderDocumentList/' +
        projectId,
    );
  }

  getUserDocument(projectId: any, scheduleRevision: any) {
    return this.http.get<any>(
      this.apiBaseUrl +
        '/api/Document/GetUserDocumentList/' +
        projectId +
        '/' +
        scheduleRevision,
    );
  }

  downloadSampleFile(projectid: string, id: string): Observable<any> {
    return this.http.get(
      this.apiBaseUrl +
        '/api/Document/DownloadProjectSample/' +
        projectid +
        '/' +
        id,
      { responseType: 'blob' },
    );
  }

  downloadTechSubmittals(projectid: string, id: string): Observable<any> {
    return this.http.get(
      this.apiBaseUrl +
        '/api/Document/DownloadProjectTechnicalSubmittal/' +
        projectid +
        '/' +
        id,
      { responseType: 'blob' },
    );
  }

  downloadTenderDocument(projectid: string, id: string): Observable<any> {
    return this.http.get(
      this.apiBaseUrl +
        '/api/Document/DownloadProjectTenderDocument/' +
        projectid +
        '/' +
        id,
      { responseType: 'blob' },
    );
  }

  downloadUserDocument(
    projectid: string,
    scheduleRevision: number,
    id: string,
  ): Observable<any> {
    return this.http.get(
      this.apiBaseUrl +
        '/api/Document/DownloadUserDocument/' +
        projectid +
        '/' +
        scheduleRevision +
        '/' +
        id,
      { responseType: 'blob' },
    );
  }

  getAllHardwaresetList() {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Search/GetHardwareSetList',
    );
  }

  getProjectListByUserId(userId: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Search/GetProjectList/' + userId,
    );
  }

  getHardwareSetListByUserId(userId: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Search/GetHardwareSetList/' + userId,
    );
  }

  getAllCompanyList() {
    return this.http.get<any>(this.apiBaseUrl + '/api/Search/GetCompanyList');
  }

  getAllConstructionProjectList(retailFlag: boolean) {
    return this.http.post<string[]>(
      `${this.apiBaseUrl}/api/Company/GetConstructionProjectList`,
      { retailFlag: retailFlag },
    );
  }

  getAllCityList() {
    return this.http.get<any>(this.apiBaseUrl + '/api/Search/GetCityList');
  }

  getAllQuotationList() {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Quotation/GetQuotationList',
    );
  }

  getAllProductList(categoryId: any, productFinishCode: any) {
    return this.http.get<any>(
      this.apiBaseUrl +
        '/api/HardwareSet/GetProductsByCategory/' +
        categoryId +
        '/' +
        productFinishCode,
    );
  }
  getAllDeactivateProductList(categoryId: any, productFinishCode: any) {
    return this.http.get<any>(
      this.apiBaseUrl +
        '/api/HardwareSet/GetDeactivateProductsByCategory/' +
        categoryId +
        '/' +
        productFinishCode,
    );
  }

  

  getAllUserList() {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Authentication/ActiveUserList',
    );
  }

  getAllProjectList(userId: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Search/GetProjectList/' + userId,
    );
  }

  getAllFilterData(filterData: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Search/GetProjectsFilter/',
      filterData,
    );
  }

  getAllFilterDataForRetail(filterData: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Search/GetProjectsFilterForRetail/',
      filterData,
    );
  }
 
  getSubProjectList(projectId: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/GetProjectHierarchy/' + projectId,
    );
  }

  checkProductIsUsed(projectId: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/HardwareSet/CheckHardwareSetUsed/' + projectId,
    );
  }

  deleteProduct(deleteProductObj: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Product/DeleteProduct',
      deleteProductObj,
    );
  }

  async uploadDocument(
    DocumentId: number,
    ProjectId: string,
    selectedReportOptionValue: string,
    UserId: number,
    FileName: string,
    CurrentIndex: number,
    ChunkCount: number,
    content: any,
  ): Promise<any> {
    const formData = new FormData();

    formData.append('ProjectId', ProjectId);
    formData.append('DocumentId', DocumentId.toString());
    formData.append('SelectedReportOption', selectedReportOptionValue);
    formData.append('UserId', UserId.toString());
    formData.append('FileName', FileName);
    formData.append('CurrentIndex', CurrentIndex.toString());
    formData.append('ChunkCount', ChunkCount.toString());
    formData.append('File', new Blob([content]), `chunk${CurrentIndex}.dat`);

    const response = await this.http
      .post<any>(`${this.apiBaseUrl}/api/Document/UploadDocument`, formData)
      .toPromise();

    return response;
  }

  getCompanyList() {
    return this.http.get<any>(this.apiBaseUrl + '/api/Search/GetCompanyList');
  }

  getCompanyWiseUsers(companyId: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/GetCompanyWiseUsers/' + companyId,
    );
  }

  getCompanyWiseUsersForRetail(companyId: any) {
    return this.http.get<any>(
      this.apiBaseUrl +
        '/api/Projects/GetCompanyWiseUsersForRetail/' +
        companyId,
    );
  }
  getUserListForSearch() {
    return this.http.get<any>(this.apiBaseUrl + '/api/Search/GetUserList');
  }

  getProjectRevision(projectId: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/DoorSchedule/GetScheduleRevisions/' + projectId,
    );
  }

  getUserListForMappingUsers(projectId: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/GetUserListForMappingUsers/' + projectId,
    );
  }

  getMappingUsers(projectId: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Projects/GetMappingUsers/' + projectId,
    );
  }

  getForecastReportData(
    projectId: any,
    quotationId: any,
    scheduleRevision: any,
  ) {
    return this.http.get<any>(
      this.apiBaseUrl +
        '/api/Projects/GetForecastReportData/' +
        projectId +
        '/' +
        quotationId +
        '/' +
        scheduleRevision,
    );
  }

  getDataByProjectRevision(
    projectId: any,

    currentprojectrevision: any,
  ): Observable<any> {
    return this.http.get<any>(
      this.apiBaseUrl +
        '/api/DoorSchedule/ProjectWiseDoorList/' +
        projectId +
        '/' +
        currentprojectrevision,
    );
  }

  updateProduct(productObj: any): Observable<any> {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Product/UpdateProduct/',
      productObj,
    );
  }

  createProduct(productObj: any): Observable<any> {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Product/AddProduct/',
      productObj,
    );
  }

  saveProductImages(id: any, file: any): Observable<any> {
    const apiUrl = this.apiBaseUrl + '/api/Image/SaveProductImages/';

    const formData = new FormData();

    if (file != null) {
      formData.append('file', file, file.name);
    }

    formData.append('data', id);

    const options = {
      headers: new HttpHeaders().set('Accept', 'application/json'),
    };

    return this.http.post<any>(apiUrl, formData, options);
  }

  getstakeholderList(projectId: any) {
    return this.http.get<any>(
      this.apiBaseUrl +
        '/api/Projects/GetProjectWiseStakeHolderList/' +
        projectId,
    );
  }

  getLogs(
    projectId: any,
    scheduleRevision: any,
    logMessage: any,
    fromDate: any,
    toDate: any,
    createdBy: any,
  ) {
    return this.http.get<any>(
      this.apiBaseUrl +
        '/api/Log/GetLogs/' +
        projectId +
        '/' +
        scheduleRevision +
        '/' +
        logMessage +
        '/' +
        fromDate +
        '/' +
        toDate +
        '/' +
        createdBy,
    );
  }

  getProjectQuotations(projectId: any, userId: any) {
    return this.http.get<any>(
      this.apiBaseUrl +
        '/api/Quotation/GetProjectQuotations/' +
        projectId +
        '/' +
        userId,
    );
  }

  getRevisonPriceQuotations(projectId: any) {
    return this.http.get<any>(
      this.apiBaseUrl +
        '/api/Quotation/GetQuotationForRevisionPrice/' +
        projectId,
    );
  }

  getUserSignatureForExcel(userId: any): Observable<any> {
    return this.http.get(
      this.apiBaseUrl +
        '/api/Authentication/GetUserSignatureForExcel/' +
        userId,
    );
  }

  AddProductFinish(productobj: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Product/AddProductFinish/',
      productobj,
    );
  }

  updateProductFinish(productobj: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Product/UpdateProductFinish/',
      productobj,
    );
  }

  deleteProductFinish(deleteProductObj: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Product/DeleteProductFinish/',
      deleteProductObj,
    );
  }

  getAllIsoQuotations(filterData: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Quotation/GetAllIsoQuotation/',
      filterData,
    );
  }

  GetBaseQuotationsByProject(projectId: any) {
    return this.http.get<any>(
      this.apiBaseUrl +
        '/api/Quotation/GetBaseQuotationsByProject/' +
        projectId,
    );
  }

  ReleaseQuotationList(projectId: any) {
    return this.http.get<any>(
      this.apiBaseUrl + '/api/Quotation/ReleaseQuotationList/' + projectId,
    );
  }

  getUsersBasedOnRevitFlag(data: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Projects/GetUsersBasedOnRevitFlag',
      data,
    );
  }
    GetAllProjectQuotations(filterData: any) {
    return this.http.post<any>(
      this.apiBaseUrl + '/api/Search/GetAllProjectQuotations/',
      filterData,
    );
  }
}
