import { BASE_API_URL } from "../core/environment/environment";
import { BaseService } from "../core/services/baseService";
import { AddFileRequest } from "../models/requests/file/addFileRequest";
import { UpdateFileRequest } from "../models/requests/file/updateFileRequest";
import { AddFileResponse } from "../models/responses/file/addFileResponse";
import { GetFileResponse } from "../models/responses/file/getFileResponse";
import { getFileByUserId } from "../models/responses/file/getFilesByUserId";
import { UpdateFileResponse } from "../models/responses/file/updateFileResponse";

class FileService extends BaseService<
  GetFileResponse,
  getFileByUserId,
  AddFileRequest,
  UpdateFileRequest,
  AddFileResponse,
  UpdateFileResponse
>{
  constructor(){
    super();
    this.apiUrl = BASE_API_URL + "Files";
  }
  
}

export default new FileService();