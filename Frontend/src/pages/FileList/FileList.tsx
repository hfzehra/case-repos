import { Form, Formik } from "formik";
import React from "react";
import { Container, Image, Table } from "react-bootstrap";

type Props = {};
const tdStyle = {
    verticalAlign: "middle",
    textAlign: "center"
  };
const FileList = (props: Props) => {
  
  const initialValues = {};

  // useEffect(() => {
  //   const fetchData = async () => {
  //     if (!userDetails.certificatesDtoItems) {
  //       try {
  //         const certificatesResult =
  //           await userProfileService.getCertificatesByUserId(Number(userId));
  //         console.log(certificatesResult.data.certificateDtoItems);
  //         addCertificatesToUserDetails(
  //           certificatesResult.data.certificateDtoItems
  //         );
  //       } catch (error) {
  //         console.log("Error fetching user data:", error);
  //       }
  //     }
  //   };

  //   fetchData();
  // }, [userDetails]);
  
  return (
    <>
      <div className="container pt-5">
        <Formik
          initialValues={initialValues}
          onSubmit={(values) => {
            console.log(values);
          }}
        >
          <Form>
            <Container>
              <label className="header-text">Dosya Listesi</label>
              <div className="row certificate">
                <div className="col-12 tobeto-light-bg ">
                  <div className="upload-area">
                    <div className="cursor-pointer">
                      <label htmlFor="fileInput">
                        <Image />
                      </label>
                    </div>
                    <div></div>
                  </div>
                </div>
              </div>
              <div className="table-responsive-sm">
                <table className="mt-8 corpTable table">
                  <thead>
                    <tr>
                      <th>Dosya Adı</th>
                      <th className="text-center">Dosya Tipi</th>
                      <th style={{ textAlign: "center" }}>İşlemler</th>
                    </tr>
                  </thead>
                  <tbody>
                    <tr>
                      {/* <td>{certificate.certificateName}</td> */}
                      <td className="table-cell">Dosya Adı</td>
                      <td className="table-cell">
                        <img
                          // src={certificate.certificateFileUrl}
                          src="fileUrl"
                          className="text-center"
                          style={{
                            display: "block",
                            margin: "0 auto",
                            minWidth: "50px",
                            minHeight: "50px",
                            maxWidth: "50px",
                            maxHeight: "50px",
                          }}
                        />
                      </td>
                      <td className="table-cell" style={{ textAlign: "center" }}>
                        <button
                          type="button"
                          className="btn fileIcon"
                          onClick={() => {
                            // toastr.info("Dosya indiriliyor");
                            // window.open(certificate.certificateFileUrl, "_blank");
                          }}
                        >
                          <img
                            src="/images/fileIcon.svg"
                            alt="File Icon"
                            style={{ width: 60 }}
                          />
                        </button>
                        <button
                          type="button"
                          className="btn trashIcon"
                          onClick={() => {}}
                        >
                          <img
                            src="/images/trashIcon.svg"
                            alt="Trash Icon"
                            style={{ width: 60 }}
                          />
                        </button>
                      </td>
                    </tr>
                  </tbody>
                </table>
              </div>
            </Container>
          </Form>
        </Formik>
      </div>
    </>
  );
};

export default FileList;
