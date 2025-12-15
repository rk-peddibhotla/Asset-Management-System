import { Component } from '@angular/core';
import { SharedModule } from '../../shared/shared-module';
import { FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import { Asset, AssetCategory } from '../../models/models';
import { Api } from '../../shared/services/api';
import { MatSnackBar } from '@angular/material/snack-bar';



export interface CategoryOption {
  displayValue: string;
  value: number;
}



@Component({
  selector: 'maintenance',
  imports: [SharedModule],
  standalone: true,
  templateUrl: './maintenance.html',
  styleUrl: './maintenance.scss',
})
export class Maintenance {
  newCategory: FormGroup;
  newAsset: FormGroup;
  deleteAsset: FormControl;
  categoryOptions: CategoryOption[] = [];

  constructor(fb: FormBuilder, private api: Api, private snackBar: MatSnackBar) {
    this.newCategory = fb.group({
      category: fb.control('', [Validators.required]),
      subCategory: fb.control('', [Validators.required]),
    });

    this.newAsset = fb.group({
      name: fb.control("", [Validators.required]),
      manufacturer: fb.control("", [Validators.required]),
      price: fb.control(0, [Validators.required]),
      category: fb.control(-1, [Validators.required]),
    });

    api.getCategories().subscribe({
      next: (res : AssetCategory[]) => {
        res.forEach(c => {
          this.categoryOptions.push({
            value: c.id,
            displayValue: `${c.category} / ${c.subCategory}`
          });
        });
      },
    });

    this.deleteAsset = fb.control("", [Validators.required]);
  }

  addNewCategory() {
    let assetCategory: AssetCategory = {
      id: 0,
      category: this.newCategory.get("category")?.value,
      subCategory: this.newCategory.get("subCategory")?.value,
    };
    this.api.addNewCategory(assetCategory).subscribe({
      next: (res) => {
        if (res === 'cannot insert') {
          this.snackBar.open('Already Exists!', 'OK');
        } else {
          this.snackBar.open('INSERTED', 'OK');
        }
      },
    });
  }

  addNewAsset() {
    let asset: Asset = {
      id: 0,
      name: this.newAsset.get('name')?.value,
      manufacturer: this.newAsset.get('manufacturer')?.value,
      assetCategoryId: this.newAsset.get('category')?.value,
      price: this.newAsset.get('price')?.value,
      assetCategory: { id: 0, category: '', subCategory: ''},
      ordered: false,
    };

    this.api.addAsset(asset).subscribe({
      next: (res) => {
        if (res === 'inserted') this.snackBar.open('Asset Added', 'OK');
      },
    });
  }

  deleteExistingAsset() {
    let id = this.deleteAsset.value;
    this.api.deleteAsset(id).subscribe({
      next: (res) => {
        if (res === "deleted")
          this.snackBar.open("Asset has been Deleted!", "OK");
      },
      error: (err) => this.snackBar.open("Asset does not Exist!", "OK"),
    });
  }

}
