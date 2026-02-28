import React, { useState } from "react";
import axios from "axios";
import { Button, Container } from "react-bootstrap";
import { Form, Formik } from "formik";
import FileInput from "../../components/Formik/FileInput";
import "../../components/Uppy/FileUp";
import FileUp from "../../components/Uppy/FileUp";

type Props = {};

const FileAdd: React.FC = () => {
  const [selectedFile, setSelectedFile] = useState<File | null>(null);
  const [fileList, setFileList] = useState<string[]>([]);

  const handleFileChange = (event: React.ChangeEvent<HTMLInputElement>) => {
    if (event.target.files && event.target.files.length > 0) {
      setSelectedFile(event.target.files[0]);
    }
  };

  const handleUpload = async () => {
    if (selectedFile) {
      const formData = new FormData();
      formData.append("file", selectedFile);

      try {
        const response = await axios.post<{ fileName: string }>(
          "/upload",
          formData,
          {
            headers: {
              "Content-Type": "multipart/form-data",
            },
          }
        );
        setFileList((prevList) => [...prevList, response.data.fileName]);
      } catch (error) {
        console.error("Error uploading file:", error);
      }
    }
  };

  const initialValues /*: userLoginRequest*/ = {
    name: "",
    file: "",
  };

  const handleLogin = async (values: any) => {};

  return (
    <Container>
      <Formik
        initialValues={initialValues}
        onSubmit={(values: any) => {
          handleLogin(values);
        }}
      >
        <Form>
          <div className="file-div">
            <label>Dosya Ekleme</label>
            <FileInput
              type="text"
              name="fname"
              className="file-add"
              placeHolder="Dosya adı"
            />
            <div className="row certificate">
              <div className="col-12 tobeto-light-bg ">
                <div className="upload-area">
                  <div className="cursor-pointer">
                    <label htmlFor="fileInput">
                      <FileUp/>
                    </label>
                  </div>
                  <div></div>
                </div>
              </div>
            </div>
            <Button  onClick={handleUpload}>
              Dosya Ekle
            </Button>
          </div>
        </Form>
      </Formik>
    </Container>
  );
};

export default FileAdd;
