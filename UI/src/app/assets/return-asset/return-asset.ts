import { Component } from '@angular/core';
import { SharedModule } from '../../shared/shared-module';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Api } from '../../shared/services/api';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Order } from '../../models/models';

@Component({
  selector: 'return-asset',
  imports: [SharedModule],
  standalone: true,
  templateUrl: './return-asset.html',
  styleUrl: './return-asset.scss',
})
export class ReturnAsset {
  returnForm: FormGroup;
  fineToPay: number | null = null;

  constructor(fb: FormBuilder, private api: Api, private snackBar: MatSnackBar){
    this.returnForm = fb.group({
      userId: fb.control(null, [Validators.required]),
      assetId: fb.control(null, [Validators.required]),
    });
  }

  getFine() {
    let userId = this.returnForm.get('userId')?.value;
    let assetId = this.returnForm.get('assetId')?.value;

    this.api.getOrdersOfUser(userId).subscribe({
      next: (res: Order[]) => {
        if (res.some((o) => !o.returned && o.assetId == assetId)) {
          let order: Order = res.filter((o) => o.assetId == assetId)[0];
          this.fineToPay = this.api.getFine(order);

        } else {
          this.snackBar.open(`User doesn't have Asset with ID: ${assetId}`, 'OK' );
        }
      },
    });
  }

  returnAsset() {
    let userId = this.returnForm.get('userId')?.value;
    let assetId = this.returnForm.get('assetId')?.value;

    this.api.returnAsset(userId, assetId, this.fineToPay!).subscribe({
      next: (res) => {
        if (res === "returned")
          this.snackBar.open("Asset has been Returned!", "OK");
        else this.snackBar.open("Asset has not Returned!", "OK");
      },
    });
  }

}
