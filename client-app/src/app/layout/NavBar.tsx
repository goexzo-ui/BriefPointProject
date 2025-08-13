import {Button, Container, Dropdown, Menu, Image} from "semantic-ui-react";
import { Link, NavLink } from "react-router-dom";
import { useStore } from "../stores/store";
import { observer } from "mobx-react-lite";

export default observer(function NavBar() {
    const {userStore: {user, logout}} = useStore();
    return (
        <Menu inverted fixed='top'>
            <Container>
                <Menu.Item as={NavLink} to='/' header>
                    <img src='/assets/logo.png' alt='logo' style={{marginRight: 10}}/>
                    BriefPoint
                </Menu.Item>
                <Menu.Item as={NavLink} to='/activities' name='Активности' />
                {/* <Menu.Item as={NavLink} to='/errors' name='Errors' /> */ /* used to test errors*/}
                <Menu.Item>
                    <Button as={NavLink} to='/createActivity' positive content='Создать' />
                </Menu.Item>
                <Menu.Item position='right'>
                    <Image avatar spaced='right' src={user?.image ? "data:image/jpeg;base64," + user?.image : '/assets/user.png'} />
                    <Dropdown pointing='top left' text={user?.displayName}>
                        <Dropdown.Menu>
                            <Dropdown.Item as={Link} to={`/profiles/${user?.username}`} text='Мой профиль' icon='user' />
                            <Dropdown.Item onClick={logout} text='Выйти' icon='power' />
                        </Dropdown.Menu>
                    </Dropdown>
                </Menu.Item>
            </Container>
        </Menu>
    )
})