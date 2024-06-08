export interface getFileByUserId {
    Id: number;
    Name: string;
    FileUrl: string;
}

export interface getFileByUserIdList {
    userProfileId: number;
    fileDtoItems: getFileByUserId[];
}