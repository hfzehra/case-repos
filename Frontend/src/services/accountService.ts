import { GetByIdAccountResponse } from "../models/responses/account/getByIdAccountResponse";
import { UpdateAccountRequest } from '../models/requests/account/updateAccountRequest';
import { UpdateAccountResponse } from '../models/responses/account/updateAccountResponse';
import { BASE_API_URL } from '../core/environment/environment';
import { GetAccountResponse } from "../models/responses/account/getAccountResponse";
import { AddAccountRequest } from "../models/requests/account/addAccountRequest";
import { AddAccountResponse } from "../models/responses/account/addAccountResponse";
import { BaseService } from "../core/services/baseService";


class AccountService extends BaseService<
  GetAccountResponse,
  GetByIdAccountResponse,
  AddAccountRequest,
  UpdateAccountRequest,
  AddAccountResponse,
  UpdateAccountResponse
>{
  constructor(){
    super();
    this.apiUrl = BASE_API_URL + "Skills";
  }
  
}

export default new AccountService();