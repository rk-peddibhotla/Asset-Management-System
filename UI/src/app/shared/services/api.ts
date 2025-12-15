import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { JwtHelperService } from '@auth0/angular-jwt';
import { map, Subject } from 'rxjs';
import { AssetCategory, Order, User, UserType } from '../../models/models';
import { Asset } from '../../models/models';

@Injectable({
  providedIn: 'root',
})
export class Api {

  baseUrl: string = "https://localhost:7236/api/Asset/";
  userStatus: Subject<string> = new Subject();
  
  constructor(private http: HttpClient, private jwt: JwtHelperService) {}

  register(user: any){
    return this.http.post(this.baseUrl + 'Register', user, {
      responseType: 'text',
    });
  }

  login(info: any){
    let params = new HttpParams()
      .append('email', info.email)
      .append('password', info.password);

    return this.http.get(this.baseUrl + 'Login', {
      params: params,
      responseType: 'text',
    });
  }

  isLoggedIn(): boolean {
    if(
      localStorage.getItem('access_token') != null && 
      !this.jwt.isTokenExpired()
    )
      return true;
    return false;
  }

  getUserInfo(): User | null {
    if(!this.isLoggedIn()) return null;
    var decodeToken = this.jwt.decodeToken();
    var user: User = {
      id: decodeToken.id,
      fullName: decodeToken.fullName,
      email: decodeToken.email,
      mobileNumber: decodeToken.mobileNumber,
      userType: UserType[decodeToken.userType as keyof typeof UserType],
      accountStatus: decodeToken.accountStatus,
      createdOn: decodeToken.createdOn,
      password: '',
    };
    return user;
  }


  logOut() {
    localStorage.removeItem("access_token");
    this.userStatus.next("loggedOff");
  }

  getAssets() {
    return this.http.get<Asset[]>(this.baseUrl + 'GetAssets');
  }

  orderAsset(asset: Asset){
    let userId = this.getUserInfo()!.id;
    let params = new HttpParams()
      .append("userId", userId)
      .append("assetId", asset.id);

      return this.http.post(this.baseUrl + 'OrderAsset', null, {
        params: params,
        responseType: "text",
      });
  }

  getOrdersOfUser(userId: number) {
    let params = new HttpParams().append('userId', userId);
    return this.http.get<any>(this.baseUrl + 'GetOrdersOfUser', {
      params: params,
    })
    .pipe(
      map((orders) => {
        let newOrders = orders.map((order: any) => {
          let newOrder: Order = {
            id: order.id,
            userId: order.userId,
            userName: order.user.fullName,
            assetId: order.assetId,
            assetName: order.asset.name,
            orderDate: order.orderDate,
            returned: order.returned,
            returnDate: order.returnDate,
            finePaid: order.finePaid,
          };
          return newOrder;
        });
        return newOrders;
      })
    );
  }

  getFine(order: Order) { 
    let today = new Date();
    let orderDate = new Date(Date.parse(order.orderDate));
    orderDate.setDate(orderDate.getDate()+10);
    if (orderDate.getTime() < today.getTime()) {
      var diff = today.getTime() - orderDate.getTime();
      let days = Math.floor(diff / (1000 * 86400));
      return days * 50;
    }
    return 0;
  }

  addNewCategory(category: AssetCategory) {
    return this.http.post(this.baseUrl + "AddCategory", category, {
      responseType: "text",
    });
  }

  getCategories() {
    return this.http.get<AssetCategory[]>(this.baseUrl + 'GetCategories');
  }

  addAsset(asset: Asset) {
    return this.http.post(this.baseUrl + "AddAsset", asset, {
      responseType: "text",
    });
  }

  deleteAsset(id: number) {
    return this.http.delete(this.baseUrl + 'DeleteAsset', {
      params: new HttpParams().append('id', id),
      responseType: 'text',
    });
  }


  returnAsset(userId: string, assetId: string, fine: number) {
    return this.http.get(this.baseUrl + 'ReturnAsset', {
      params: new HttpParams()
        .append('userId', userId)
        .append('assetId', assetId)
        .append('fine', fine),
      responseType: 'text',
    });
  }

  getUsers() {
    return this.http.get<User[]>(this.baseUrl + 'GetUsers');
  }

  approveRequest(userId: number) {
    return this.http.get(this.baseUrl + "ApproveRequest", {
      params: new HttpParams().append("userId", userId),
      responseType: "text",
    });
  }


  getOrders() {
    return this.http.get<any>(this.baseUrl + "GetOrders").pipe(
      map((orders) => {
        let newOrders = orders.map((order: any) => {
          let newOrder: Order = {
            id: order.id,
            userId: order.userId,
            userName: order.user.fullName,
            assetId: order.assetId,
            assetName: order.asset.name,
            orderDate: order.orderDate,
            returned: order.returned,
            returnDate: order.returnDate,
            finePaid: order.finePaid,
          };
          return newOrder;
        });
        return newOrders;
      })
    );
  }

  sendEmail() {
    return this.http.get(this.baseUrl + "SendEmailForPendingReturns", {
      responseType: "text",
    });
  }

}

  