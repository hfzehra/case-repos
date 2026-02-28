export interface getFileByUserId {
    id: number;
    fileName: string;
    fileUrl: string;
}

export interface getFileByUserIdList {
    accountId: number;
    fileDtoItems: getFileByUserId[];
}