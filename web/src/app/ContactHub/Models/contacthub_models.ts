export interface Industry {
    industryID: string;
    industryName: string;
    industryDetails: string;
    isActive: boolean;
    recStartDate: string;
    recBy: string;
    recEndDate: string;
}

export interface JobTitle {
    jobTitleID: string;
    jobTitleName: string;
    jobTitleDetails: string;
    isActive: boolean;
    recStartDate: string;
    recBy: string;
    recEndDate: string;
}

export interface GetAllContactData {
    companyContactID:string;
    companyID:string;
    jobTitleID:string;
    jobTitleName:string;
    contactName:string;
    address:string;
    countryID:string;
    cityID:string;
    zipCode:string;
    cCLandlineNo1:string;
    landlineNo1:string;
    cCLandlineNo2:string;
    landlineNo2:string;
    cCMobileNo1:string;
    mobileNo1:string;
    cCMobileNo2:string;
    mobileNo2:string;
    emailID:string;
}