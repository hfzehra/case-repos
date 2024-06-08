export interface getCertificateByUserId {
    Id: number;
    Name: string;
    FileUrl: string;
}

export interface getCertificateByUserIdList {
    userProfileId: number;
    certificateDtoItems: getCertificateByUserId[];
}