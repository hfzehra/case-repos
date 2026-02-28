
// import { BASE_API_URL } from "../core/environment/environment";
// import axiosInstance from "../core/interceptors/axiosInterceptor";
// import { userLoginRequest } from "../models/requests/user/userLoginRequest";
// import { userRegisterRequest } from "../models/requests/user/userRegisterRequest";

import axios from "axios";
import { userLoginRequest } from "../models/requests/user/userLoginRequest";
import { UserLoginResponse } from "../models/responses/user/userLoginResponse";
import { BASE_API_URL } from "../core/environment/environment";
import { RegisterUserResponse } from "../models/responses/user/registerUserResponse";
import { RegisterUserRequest } from "../models/requests/user/registerUserRequest";


// class UserService {
//     addUser(userData: userRegisterRequest) {
//       return axiosInstance.post(BASE_API_URL + "Auth/Register", userData);
//     }
  
//     loginUser(userData: userLoginRequest) {
//       return axiosInstance.post(BASE_API_URL + "Auth/Login", userData);
//     }
  
//     refreshToken(){
//       return axiosInstance.get(BASE_API_URL + "Auth/RefreshToken");
//     }
//   }
  
//   export default new UserService();



class UserService {
    private axiosInstance;

    constructor() {
        this.axiosInstance = axios.create();

        this.axiosInstance.interceptors.request.use(
            config => {
                const token = localStorage.getItem('token');
                if (token) {
                    config.headers['Authorization'] = `Bearer ${token}`;
                }
                return config;
            },
            error => {
                return Promise.reject(error);
            }
        );
    }

    addUser(userData: RegisterUserRequest): Promise<RegisterUserResponse> {
        return this.axiosInstance.post<RegisterUserResponse>(BASE_API_URL + "Auth/Legister", userData)
            .then(response => response.data)
            .catch(error => {
                console.error('Registration failed:', error.response ? error.response.data : error.message);
                throw error;
            });
    }

    loginUser(userData: userLoginRequest): Promise<UserLoginResponse> {
        return this.axiosInstance.post<UserLoginResponse>(BASE_API_URL + 'Auth/Login', userData)
            .then(response => response.data)
            .catch(error => {
                console.error('Login failed:', error.response ? error.response.data : error.message);
                throw error;
            });
    }
}

export default new UserService();