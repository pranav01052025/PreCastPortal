import { environment } from "../../../environments/environment";

const apiBaseUrl = environment.apiBaseUrl;
export const api_constants = {
    // Company
    add_company_api_path: apiBaseUrl + "/api/Company/AddCompany",
    update_company_api_path: apiBaseUrl + "/api/Company/UpdateCompany",
    get_all_company_api_path: apiBaseUrl + "/api/Company/GetAllCompanyList",
    get_all_companylist_api_path:apiBaseUrl+"/api/Company/GetAllCompanyList",
    get_company_by_companyID_api_path: apiBaseUrl + "/api/Company/GetCompanyByCompanyID",
    ContactHub_Generate_Pdf_api_path: apiBaseUrl + "/api/Company/ContactHubGeneratePdf",

    // Industry
    add_industry_api_path: apiBaseUrl + "/api/Company/AddIndustry",
    update_industry_api_path: apiBaseUrl + "/api/Company/UpdateIndustry",
    get_all_industry_api_path: apiBaseUrl + "/api/Company/GetAllIndustry",
    get_industry_by_industryID_api_path: apiBaseUrl + "/api/Company/GetIndustryByIndustryID",
    delete_industry:apiBaseUrl + "/api/Company/DeleteIndustry",

    // Company Contact
    add_company_contact_api_path: apiBaseUrl + "/api/Company/AddCompanyContactDetails",
    update_company_contact_api_path: apiBaseUrl + "/api/Company/UpdateCompanyContact",
    get_all_company_contact_api_path: apiBaseUrl + "/api/Company/GetAllCompanyContact",
    get_company_contact_By_CompanyID_api_path: apiBaseUrl + "/api/Company/GetCompanyContactsByCompanyID",
    get_company_contact_By_companycontactID_api_path: apiBaseUrl + "/api/Company/GetCompanyContactByCompanyContactID",

    get_CompanyContacts_By_ContactName_api_path: apiBaseUrl + "/api/Company/GetCompanyContactsByContactName",
    get_Company_By_IndustryName_api_path: apiBaseUrl + "/api/Company/GetCompanyByIndustryName",
    get_Company_By_ProjectName_api_path: apiBaseUrl + "/api/Company/GetCompanyByProjectName",
    get_Company_By_CountryName_api_path: apiBaseUrl + "/api/Company/GetCompanyByCountryName",
    get_Company_By_CityName_api_path: apiBaseUrl + "/api/Company/GetCompanyByCityName",

    isContactName_exist_api_path: apiBaseUrl + "/api/Company/IsContactNameExist",
    isUpdateContactName_exist_api_path: apiBaseUrl + "/api/Company/IsUpdateContactNameExist",

    delete_Company:apiBaseUrl + "/api/Company/DeleteCompany",
    delete_CompanyContact:apiBaseUrl + "/api/Company/DeleteContact",

    // Job Title
    add_job_title_api_path: apiBaseUrl + "/api/CompanyContact/AddJobTitle",
    update_job_title_api_path: apiBaseUrl + "/api/CompanyContact/UpdateJobTitle",
    get_all_job_title_api_path: apiBaseUrl + "/api/CompanyContact/GetAllJobTitle",
    get_job_title_By_jobtitleID_api_path: apiBaseUrl + "/api/CompanyContact/GetJobTitleByJobTitleID",
    delete_job_title:apiBaseUrl + "/api/CompanyContact/DeleteJobTitle",

    // Country & City
    get_geo_location_list_api_path: apiBaseUrl + "/api/Company/GeoLocationList",
    get_country_list_api_path: apiBaseUrl + "/api/Company/CountryList/",
    get_all_countries_list_api_path: apiBaseUrl + "/api/Company/AllCountriesList",
    get_city_list_api_path: apiBaseUrl + "/api/Company/CityList/",
    get_country_code_list_api_path: apiBaseUrl + "/api/Company/GetCountryCode",
    get_currency_list_api_path: apiBaseUrl + "/api/Company/GetCurrencyList",

    //Projects
    get_projects_by_companyID_api_path: apiBaseUrl + "/api/Company/GetProjectsByCompanyID/",
}
