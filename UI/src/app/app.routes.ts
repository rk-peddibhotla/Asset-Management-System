import { Routes } from '@angular/router';
import { PageNotFound } from './shared/components/page-not-found/page-not-found';
import { Register } from './auth/register/register';
import { Login } from './auth/login/login';
import { AssetStore } from './assets/asset-store/asset-store';
import { UserOrders } from './users/user-orders/user-orders';
import { Profile } from './users/profile/profile';
import { Maintenance } from './assets/maintenance/maintenance';
import { ReturnAsset } from './assets/return-asset/return-asset';
import { ApprovalRequests } from './users/approval-requests/approval-requests';
import { AllOrders } from './users/all-orders/all-orders';



export const routes: Routes = [
    { path: "login", component: Login },
    { path: "register", component: Register },
    { path: "home", component: AssetStore },
    { path: "my-orders", component: UserOrders },
    { path: "maintenance", component: Maintenance },
    { path: "return-asset", component: ReturnAsset },
    { path: "approval-requests", component: ApprovalRequests },
    { path: "all-orders", component: AllOrders },
    { path: "profile", component: Profile },
    { path: "**", component: PageNotFound},

];
