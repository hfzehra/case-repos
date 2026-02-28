import React from 'react'
import './navigate.css';
import Container from 'react-bootstrap/Container';
import Nav from 'react-bootstrap/Nav';
import Navbar from 'react-bootstrap/Navbar';
import { Link } from 'react-router-dom';


type Props = {}

const Navigation = (props: Props) => {
  return (
    <>
      <Navbar expand="xxl" className="bg-body-tertiary custom-navbar position-fixed w-100">
        <Container fluid>
          <Navbar.Collapse id="responsive-navbar-nav">
            <Nav className="me-auto my-2 my-lg-0 ml-auto nav-style">
              <ul className="d-xxl-flex navbar-nav nav-list">
                <li className="nav-item">
                  <Nav.Item className='nav-item2'>
                    <Link to={"/"} className="navbar-tab">
                      Anasayfa
                    </Link>
                  </Nav.Item>
                </li>
                <li className="nav-item">
                  <Nav.Item className='nav-item2'>
                    <Link to={"/file"} className="navbar-tab">
                      Dosya Liste
                    </Link>
                  </Nav.Item>
                </li>
                <li className="nav-item">
                  <Nav.Item className='nav-item2'>
                    <Link to={"/fileAdd"} className="navbar-tab">
                      Dosya Ekleme
                    </Link>
                  </Nav.Item>
                </li>
              </ul>
            </Nav>
            <Nav style={{ maxHeight: "100px" }}>
              {/* Ekstra Nav öğeleri buraya eklenebilir */}
            </Nav>
          </Navbar.Collapse>
        </Container>
      </Navbar>
    </>
  )
}

export default Navigation;