export interface NotApprovedProjectList {
  projectId: string;
  projectName: string;
  projectDescription: string;
  projectStage: string;
  geographicalLocation: string;
  country: string;
  city: string;
  buildingType: string;
  projectImage: string;
  customerReferenceNumber: string;
  projectRevision: number;
  createdDate: string;
  lastUpdatedBy: string;
  companyId: string;
  isArchived: true;
  isApproved: true;
  currency: string;
  price: string;
  approvedBy: string;
  rejectReason: string;
  approvalDate: string;
  userName: string;
  companyName: string;
  selectedUserIds: [],
  selectedCurrency: '',
  selectedInternalUserIds: [];
}
