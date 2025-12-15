import { NgModule } from '@angular/core';
import { AssetStore } from './asset-store/asset-store';
import { SharedModule } from '../shared/shared-module';



@NgModule({
  declarations: [AssetStore],
  imports: [SharedModule],
})
export class AssetsModule { }
