import { GetByIdAccountResponse } from "../models/responses/account/getByIdAccountResponse";
import { UpdateAccountRequest } from '../models/requests/account/updateAccountRequest';
import { UpdateAccountResponse } from '../models/responses/account/updateAccountResponse';
import { GetAccountResponse } from "../models/responses/account/getAccountResponse";
import { AddAccountRequest } from "../models/requests/account/addAccountRequest";
import { AddAccountResponse } from "../models/responses/account/addAccountResponse";
import { BaseService } from "../core/services/baseService";
import { AxiosResponse } from "axios";
import { getFileByUserIdList } from "../models/responses/file/getFilesByUserId";
import errorInstance from "../core/interceptors/errorInterceptor";
import { BASE_API_URL } from "../core/environment/environment";


class AccountService extends BaseService<
  GetAccountResponse,
  GetByIdAccountResponse,
  AddAccountRequest,
  UpdateAccountRequest,
  AddAccountResponse,
  UpdateAccountResponse
>{
  public File :string;
  constructor(){
    super();
    this.apiUrl = BASE_API_URL + "Accounts";
    this.File = this.apiUrl +"/getAllFiles";
  }
  
  getFilesByUserId(id: number): Promise<AxiosResponse<getFileByUserIdList, any>> {
		return errorInstance.get<getFileByUserIdList>(this.File + "/" + id);
	}
}

export default new AccountService();