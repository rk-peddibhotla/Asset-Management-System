import { Component } from '@angular/core';
import { Asset, AssetsByCategory } from '../../models/models';
import { Api } from '../../shared/services/api';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'asset-store',
  standalone: false,
  templateUrl: './asset-store.html',
  styleUrl: './asset-store.scss',
})
export class AssetStore {
  displayedColumns: string[] = [
    'id',
    'name',
    'manufacturer',
    'price',
    'available',
    'order',
  ];
  assets: Asset[] = [];
  assetsToDisplay: AssetsByCategory[] = [
    {
      assetCategoryId: 1,
      category: 'C',
      subCategory: 'S',
      assets: [
        {
          id: 1,
          name: 'N',
          manufacturer: 'M',
          price: 100,
          ordered: false,
          assetCategoryId: 1,
          assetCategory: { id: 1, category: '', subCategory: ''},
        },
      ],
    },
  ];

  constructor(private api: Api, private snackBar: MatSnackBar) {
    api.getAssets().subscribe({
      next: (res: Asset[]) => {
        this.assets = [];
        res.forEach((a) => this.assets.push(a));

        this.updateList();
      },
    });
  }

  updateList() {
      this.assetsToDisplay = [];
        for (let asset of this.assets) {
          let categoryExists = false;
          let categoryAsset: AssetsByCategory | null;
          for (let assetsToDisplay of this.assetsToDisplay) {
            if (assetsToDisplay.assetCategoryId == asset.assetCategoryId) {
              categoryExists = true;
              categoryAsset = assetsToDisplay;
            }
          }
          if(categoryExists) {
            categoryAsset!.assets.push(asset);
          }
          else {
            this.assetsToDisplay.push({
              assetCategoryId: asset.assetCategoryId,
              category: asset.assetCategory.category,
              subCategory: asset.assetCategory.subCategory,
              assets: [asset],
            });
          }
        }
  }

  searchAssets(value: string) {
    this.updateList();
    value = value.toLowerCase();
    this.assetsToDisplay = this.assetsToDisplay.filter((assetToDisplay) => {
      assetToDisplay.assets = assetToDisplay.assets.filter(asset => {
        return asset.name.toLowerCase().includes(value);
      });
      return assetToDisplay.assets.length > 0;
    });

  }

  getAssetCount() {
    let count = 0;
    this.assetsToDisplay.forEach((a) => (count += a.assets.length));
    return count;
  }

  orderAsset(asset: Asset) {
    this.api.orderAsset(asset).subscribe({
      next: res => {
        if (res === "ordered") {
          asset.ordered = true;
          let today = new Date();
          let returnDate = new Date();
          returnDate.setDate(today.getDate() + 10);
          this.snackBar.open(asset.name + ' has been ordered! You will have to return on ' + returnDate.toDateString(), 'OK');
        } else {
          this.snackBar.open('You already have 3 orders pending to return.', 'OK');
        }
      },
    });

  }
}
