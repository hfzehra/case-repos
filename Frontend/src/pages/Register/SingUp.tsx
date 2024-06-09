import { Form, Formik } from "formik";
import React from "react";
import FormikInput from "../../components/Formik/FormikInput";
import { Button } from "react-bootstrap";
import "../Login/Login.css";
import { parseJwt } from "../../utilities/parseJwt";
import { useNavigate } from "react-router-dom";
import userService from "../../services/userService";

type Props = {};

const SignupForm = (prop: Props) => {
  const initialValues /*: userLoginRequest*/ = {
    email: "",
    password: "",
  };

  const navigate = useNavigate();

  const handleRegister = async (values: any) => {
    // try {
    //   const result = await userService.addUser(values);

    //   const decodedToken = parseJwt(result.data.token);
    //   const userId =
    //     decodedToken[
    //       "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"
    //     ];
    //   localStorage.setItem("token", result.data.token);
    //   let firstLoginData = {
    //     user: userId,
    //     isFirstLogin: true,
    //   };
    //   localStorage.setItem("firstLogin", JSON.stringify(firstLoginData));
      
    //   //toastr.success(RegisterSuccessToastrMsg);
    //   navigate("/giris");
    
    // } catch (error) {
    //   console.error("Kullanıcı kaydı sırasında bir hata oluştu:", error);
    // }
  };

  return (
    <div className="signup">
      <Formik
        initialValues={initialValues}
        onSubmit={(values: any) => {
          handleRegister(values);
        }}
      >
        <Form>
          <label htmlFor="chk" aria-hidden="true">
            Sign up
          </label>
          <FormikInput type="email" name="email" placeHolder="Email" />
          <FormikInput type="password" name="pswd" placeHolder="Password" />
          <FormikInput
            type="password"
            name="cpswd"
            placeHolder="Confirm Password"
          />
          <Button className="button">Sign up</Button>
        </Form>
      </Formik>
    </div>
  );
};

export default SignupForm;
