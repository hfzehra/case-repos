import { Form, Formik } from "formik";
import React, { useState } from "react";
import { Container, Image, Table } from "react-bootstrap";
import fileService from "../../services/fileService";
import accountService from "../../services/accountService";
import { getFileByUserId } from "../../models/responses/file/getFilesByUserId";
import ControlPopup from "../../components/Popup/ControlPopup";

type Props = {};
const tdStyle = {
  verticalAlign: "middle",
  textAlign: "center",
};
const FileList = (props: Props) => {
  const [fileAccount, setFileAccount] = useState<getFileByUserId[]>([]);
  const [deleteFiles, setDeleteFiles] = useState(Number);
  const initialValues = {};
  const [show, setShow] = useState(false);
  const handleClose = () => setShow(false);
  const handleShow = () => setShow(true);

  const fetchSkillbyUserId = async () => {
    try {
      const result = await accountService.getFilesByUserId(1);
      setFileAccount(result.data.fileDtoItems);
    } catch (error) {
      console.error("API isteği sırasında bir hata oluştu:", error);
    }
  };

  const handleDeletedFile = async (fileId: number) => {
    try {
      const result = await fileService.delete(fileId);
      fetchSkillbyUserId();
      setShow(false);
    } catch (error) {
      console.error("Delete işlemi sırasında bir hata oluştu:", error);
    }
  };

  return (
    <>
      <div className="container pt-5">
        <Formik
          initialValues={initialValues}
          onSubmit={(values) => {
            console.log(values);
          }}
        >
          <Container>
            <label className="header-text">Dosya Listesi</label>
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
                    <Form>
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
                    </Form>
                    {fileAccount.map((file:any) => (
                    <td className="table-cell" style={{ textAlign: "center" }}>
                      <button
                        type="button"
                        className="btn fileIcon"
                        onClick={() => {
                          setDeleteFiles(file.id);
                          handleShow();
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
                      <ControlPopup
                        title="Dosyayı silmek istediğinizden emin misiniz?"
                        description="Daha sonra tekrardan listeden istediğiniz yetkinliği ekleyebilirsiniz."
                        buttonYes={true}
                        buttonNo={true}
                        message="Dosya silindi"
                        show={show}
                        hide={handleClose}
                        delete={() => handleDeletedFile(deleteFiles)}
                      />
                    </td>
                    ))}
                  </tr>
                </tbody>
              </table>
            </div>
          </Container>
        </Formik>
      </div>
    </>
  );
};

export default FileList;
