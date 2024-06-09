
import { BASE_API_URL } from "../core/environment/environment";
import axiosInstance from "../core/interceptors/axiosInterceptor";
import { userLoginRequest } from "../models/requests/user/userLoginRequest";
import { userRegisterRequest } from "../models/requests/user/userRegisterRequest";


class UserService {
    addUser(userData: userRegisterRequest) {
      return axiosInstance.post(BASE_API_URL + "Auth/Register", userData);
    }
  
    loginUser(userData: userLoginRequest) {
      return axiosInstance.post(BASE_API_URL + "Auth/Login", userData);
    }
  
    refreshToken(){
      return axiosInstance.get(BASE_API_URL + "Auth/RefreshToken");
    }
  }
  
  export default new UserService();