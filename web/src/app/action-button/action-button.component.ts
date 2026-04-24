import { Component } from '@angular/core';
import { ICellRendererAngularComp } from 'ag-grid-angular';
import { ICellRendererParams } from 'ag-grid-community';

@Component({
  selector: 'app-action-button',
  templateUrl: './action-button.component.html',
  styleUrls: ['./action-button.component.css'],
})
export class ActionButtonComponent implements ICellRendererAngularComp {
  params: any;
  iconName: string = 'visibility';
  editContactHub: string = 'edit';
  deleteContactHub: string = 'delete';
  deleteIconNameForProduct: string = 'delete';
  deleteIconName: string = 'delete';
  deleteProduct: string = 'delete';
  statusButton: string = 'Release';
  downloadIcon: string = 'download';
  downloadQuotationIcon: string = 'download';
  downloadISOIcon: string = 'download1';
  downloadSubmittalsIcon: string = 'downloads';
  downloadJobOrdersIcon: string = 'downloads';
  deleteJobOrdersIcon: string = 'delete';
  editJobOrderIcon: string = 'edit';
  addIconName: string = 'add';
  type: 'button' | 'image' = 'button';
  imageUrl: string = '';
  exportExcelBtn: string = 'Export To Excel';

  agInit(
    params: ICellRendererParams & {
      iconName?: string;
      type?: 'button' | 'image';
      imageUrl?: string;
    }
  ): void {
    this.refresh(params);
    this.params = params;
    this.iconName = params.iconName || 'visibility';
    this.type = params.type || 'button';
    this.imageUrl = params.imageUrl + this.params.data.productId || '';
  }

  actionClicked(): void {
    if (this.params.actionClicked) {
      this.params?.actionClicked(this.params.data);
    }
  }

  contactHubClicked(): void {
    if (this.params.contactHubClicked) {
      this.params?.contactHubClicked(
        this.params.data.companyContactID,
        this.params.data.companyID
      );
    }
  }

  contactHubDelete(): void {
    if (this.params.contactHubDelete) {
      this.params?.contactHubDelete(this.params.data.companyContactID);
    }
  }

  rejectionClicked(): void {
    if (this.params.rejectionClicked) {
      this.params?.rejectionClicked(this.params.data);
    }
  }

  approvalClicked(): void {
    if (this.params.approvalClicked) {
      this.params?.approvalClicked(this.params.data);
    }
  }

  deleteClicked(): void {
    if (this.params.deleteClicked) {
      this.params?.deleteClicked(this.params.data.productId);
    }
  }

  deleteClickedProductFinish(): void {
    if (this.params.deleteClickedProductFinish) {
      this.params?.deleteClickedProductFinish(this.params.data);
    }
  }
  addClicked(): void {
    if (this.params.addClicked) {
      this.params?.addClicked(this.params.data);
    }
  }

  statusClicked(): void {
    if (this.params.statusClicked) {
      this.params?.statusClicked(this.params.data);
    }
  }

   downloadClicked(): void {
    if (this.params.downloadClicked) {
      this.params?.downloadClicked(
        this.params.data.quotationId,
        this.params.data.scheduleRevision,
        this.params.data.quotationRevision
      );
    }
  }

  downloadQuotationClicked(): void {
    if (this.params?.downloadQuotationClicked && this.params?.data) {
      const { quotationId, quotationRevision, scheduleRevision } =
        this.params.data;

      this.params.downloadQuotationClicked(
        quotationId,
        quotationRevision,
        scheduleRevision
      );
    } else {
      console.error('Missing params or data in ActionButtonComponent');
    }
  }

  downloadISOClicked(): void {
    if (this.params.downloadISOClicked) {
      this.params?.downloadISOClicked(this.params.data);
    }
  }

  downloadSubmittals(): void {
    if (this.params.downloadSubmittals) {
      this.params?.downloadSubmittals(this.params.data.id, this.params.data.fileName);
    }
  }

  downloadJobOrders(): void {
    if (this.params.downloadJobOrders) {
      this.params?.downloadJobOrders(this.params.data.jobNumber);
    }
  }

  editJobOrders(): void {
    if (this.params.editJobOrders) {
      this.params?.editJobOrders(this.params.data.jobNumber);
    }
  }

  deleteJobOrder(): void {
    if (this.params.deleteJobOrder) {
      this.params?.deleteJobOrder(this.params.data.jobNumber);
    }
  }

  refresh(params: ICellRendererParams): boolean {
    this.params = params;
    return true;
  }

  deleteProducts(): void {
    if (this.params.deleteProducts) {
      this.params?.deleteProducts(this.params.data.projectId);
    }
  }

  exportExcelClicked(): void {
    if (this.params.exportExcelClicked) {
      this.params?.exportExcelClicked(this.params.data.quotationId);
    }
  }
}